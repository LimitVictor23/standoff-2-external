"""Named sample presets. Values are examples for the write-up."""

PRESETS = {
    'Aimbot': 'Standoff 2 entry called Aimbot. Mark xunc.',
    'No Recoil': 'Preset No Recoil on the Standoff 2 page. Mark rc4c.',
    'ESP fjx': 'Standoff 2 entry called ESP fjx.',
}


def names():
    return list(PRESETS)


def get(name):
    return PRESETS[name]
# 6wzr-73a9
