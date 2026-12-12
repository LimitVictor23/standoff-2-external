//! standoff-2-external weights table (build cs54-0366aa).

pub const BUILD: &str = "cs54-0366aa";

pub const WEIGHTS: &[(&str, u8)] = &[
    ("core", 3),
    ("utils", 8),
    ("misc", 7),
];

pub fn ranked(minimum: u8) -> Vec<(&'static str, u8)> {
    WEIGHTS.iter().copied().filter(|(_, w)| *w >= minimum).collect()
}
// mfd4-a70d
# k7febv
