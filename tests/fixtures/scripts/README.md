# Regenerating pvlib fixtures

Create and activate a virtual environment, then install the pinned pvlib version:

```sh
python3 -m venv .venv
source .venv/bin/activate
pip install pvlib==0.16.1
```

From the repository root, regenerate the Spencer (1971) equation-of-time fixture:

```sh
python tests/fixtures/scripts/equation_of_time_spencer71.py
```

The scripts write fixtures under `tests/pv.Tests/Fixtures/`:

```sh
python tests/fixtures/scripts/equation_of_time_spencer71.py
python tests/fixtures/scripts/solarposition_helpers.py
python tests/fixtures/scripts/solarposition_analytical.py
python tests/fixtures/scripts/solar_zenith_analytical.py
python tests/fixtures/scripts/sun_rise_set_transit_spa_polar.py
python tests/fixtures/scripts/spa_time.py
python tests/fixtures/scripts/ephemeris.py
python tests/fixtures/scripts/atmosphere_pres2alt_alt2pres.py
```

`solarposition_helpers.py` generates `solarposition_day_helpers.json` and
`hour_angle.json` for scalar and array dispatch of all six analytical helpers.
It covers all 366 leap-year days, fractional days, day-angle offsets (1, 0,
81, and -284), empty arrays, NaN propagation (encoded as JSON null), UTC and
positive/negative fractional offsets, date-line longitudes, midnight, and
subsecond timestamps. Expected values are calculated by pvlib, not by the
.NET implementation.
`solarposition_analytical.py` covers leap-year day-of-year values and
non-hourly timestamps with a fixed UTC offset.
`solar_zenith_analytical.py` reproduces pvlib's analytical zenith test for 2015,
including the SPA comparison and array boundary angles.
`sun_rise_set_transit_spa_polar.py` captures nullable sunrise/sunset events
with independently calculated transit times.
`spa_time.py` covers Julian time scales, historical calendar dates, and
delta-T polynomial boundaries using pvlib's SPA test constants.
`ephemeris.py` covers the native ephemeris position outputs, fixed-offset
timestamps, and scalar and array pressure/temperature inputs.
`atmosphere_pres2alt_alt2pres.py` covers pressure/altitude conversions using
upstream atmosphere test inputs, solar-position inputs, and numerical edge cases.
