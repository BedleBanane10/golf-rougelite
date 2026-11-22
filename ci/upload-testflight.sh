#!/usr/bin/env bash
# Unity Build Automation → iOS target → Advanced settings → Post-Build Script.
# Set ASC_APP_ID, ASC_API_KEY_ID, ASC_API_ISSUER_ID and the secret
# ASC_API_PRIVATE_KEY_B64 (base64 of the complete App Store Connect .p8 file).
set +x
exec python3 - <<'PY'
import base64
import binascii
import json
import os
from pathlib import Path
import plistlib
import re
import subprocess
import sys
from tempfile import TemporaryDirectory
from zipfile import BadZipFile, ZipFile


def find_ipa():
    player_path = Path(os.environ.get("UNITY_PLAYER_PATH", ""))
    if player_path.suffix.lower() == ".ipa" and player_path.is_file():
        return player_path.resolve()

    output_directory = os.environ.get("OUTPUT_DIRECTORY")
    if not output_directory:
        raise ValueError("Unity did not provide an IPA path or OUTPUT_DIRECTORY.")

    packages = [path for path in Path(output_directory).rglob("*.ipa") if path.is_file()]
    if len(packages) != 1:
        raise ValueError(f"Expected exactly one IPA under OUTPUT_DIRECTORY, found {len(packages)}.")
    return packages[0].resolve()


def read_release_metadata(ipa):
    with ZipFile(ipa) as archive:
        entries = set(archive.namelist())
        plists = [name for name in entries if re.fullmatch(r"Payload/[^/]+\.app/Info\.plist", name)]
        if len(plists) != 1:
            raise ValueError("The IPA must contain exactly one iOS app.")
        signature = plists[0].removesuffix("Info.plist") + "_CodeSignature/CodeResources"
        if signature not in entries:
            raise ValueError("The IPA is missing its app signature. Check the iOS signing credentials.")
        info = plistlib.loads(archive.read(plists[0]))

    if info.get("CFBundleIdentifier") != "com.golfroguelite.firsthole":
        raise ValueError("The IPA Bundle ID does not match com.golfroguelite.firsthole.")
    return info


def upload():
    ipa = find_ipa()
    info = read_release_metadata(ipa)
    app_id = os.environ["ASC_APP_ID"]
    key_id = os.environ["ASC_API_KEY_ID"]
    issuer_id = os.environ["ASC_API_ISSUER_ID"]
    encoded_key = os.environ.pop("ASC_API_PRIVATE_KEY_B64")
    if not app_id.isdecimal() or not re.fullmatch(r"[A-Z0-9]{10}", key_id) or not issuer_id:
        raise ValueError("Check ASC_APP_ID, ASC_API_KEY_ID and ASC_API_ISSUER_ID.")
    try:
        key = base64.b64decode(encoded_key, validate=True)
    except binascii.Error:
        raise ValueError("ASC_API_PRIVATE_KEY_B64 must contain the .p8 file encoded as one line of base64.") from None
    if not key:
        raise ValueError("ASC_API_PRIVATE_KEY_B64 is empty.")

    with TemporaryDirectory(prefix="testflight-") as key_directory:
        key_path = Path(key_directory) / f"AuthKey_{key_id}.p8"
        key_path.touch(mode=0o600)
        key_path.write_bytes(key)
        result = subprocess.run(
            [
                "xcrun", "altool", "--upload-package", str(ipa), "--platform", "ios",
                "--apple-id", app_id, "--bundle-id", info["CFBundleIdentifier"],
                "--bundle-version", info["CFBundleVersion"],
                "--bundle-short-version-string", info["CFBundleShortVersionString"],
                "--api-key", key_id, "--api-issuer", issuer_id, "--output-format", "json",
            ],
            env={**os.environ, "API_PRIVATE_KEYS_DIR": key_directory},
            stdout=subprocess.PIPE,
            text=True,
        )

    print(result.stdout, end="")
    if result.returncode:
        return result.returncode
    response = json.loads(result.stdout)
    if response.get("product-errors") or response.get("errors"):
        return 1
    return 0


try:
    sys.exit(upload())
except KeyError as error:
    print(f"Missing TestFlight upload setting or IPA metadata field: {error}.", file=sys.stderr)
except (BadZipFile, OSError, ValueError) as error:
    print(f"TestFlight upload failed: {error}", file=sys.stderr)
sys.exit(1)
PY
