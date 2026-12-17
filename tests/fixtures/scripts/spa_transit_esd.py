import json
from pathlib import Path

import numpy as np
import pandas as pd
import pvlib
from pvlib import spa


def main():
    if pvlib.__version__ != "0.16.1":
        raise RuntimeError("Fixtures require pvlib 0.16.1")

    definitions = [
        ("greenwich_south", ["1996-07-05", "2004-12-04"], -35.0, 0.0, [64, 64]),
        ("greenwich_north", ["1994-01-02"], 35.0, 0.0, [64]),
        ("golden", ["2015-01-02", "2015-04-02", "2015-08-02", "2015-12-02"],
         39.0, -105.0, [64, 64, 64, 64]),
        ("beijing", ["2015-01-02", "2015-04-02", "2015-08-02", "2015-12-02"],
         39.917, 116.383, [64, 64, 64, 64]),
        ("right_ascension_wrap", ["2024-03-19", "2024-03-20", "2024-03-21", "2024-03-22"],
         30, 0, [0, 67, 120, 300]),
        ("previous_utc_day", ["2024-02-29", "1969-12-31"], 0, 170, [67, 40]),
        ("next_utc_day", ["2024-02-29", "1969-12-31"], 0, -170, [67, 40]),
        ("polar", ["2024-06-21", "2024-12-21"], 78, 15, [69, 70]),
    ]
    cases = []
    for name, days, lat, lon, delta_t in definitions:
        timestamps = pd.DatetimeIndex(days, tz="UTC")
        dates = np.array([t.timestamp() for t in timestamps])
        delta_t = np.array(delta_t, dtype=float)
        with np.errstate(invalid="ignore"):
            result = spa.transit_sunrise_sunset(dates, lat, lon, delta_t, 1)
        cases.append({
            "name": name,
            "kind": "transit",
            "inputs": {"dates": dates.tolist(), "lat": lat, "lon": lon, "deltaT": delta_t.tolist()},
            "expected": {
                key: [float(value) if np.isfinite(value) else None for value in values]
                for key, values in zip(("transit", "sunrise", "sunset"), result)
            },
        })

    times = pd.to_datetime([
        "2003-10-17T12:30:30-07:00", "1969-12-31T23:59:59+00:00",
        "2024-02-29T12:34:56+00:00", "2024-12-31T23:45:00+00:00",
    ], utc=True)
    unix = np.array([t.timestamp() for t in times])
    delta_t = np.array([64.0, 40.0, 69.0, 70.0])
    cases.append({
        "name": "mixed_dates",
        "kind": "distance",
        "inputs": {"unixtime": unix.tolist(), "deltaT": delta_t.tolist()},
        "expected": {"distance": spa.earthsun_distance(unix, delta_t, 1).tolist()},
    })
    output = Path(__file__).resolve().parents[2] / "pv.Tests" / "Fixtures" / "spa_transit_esd.json"
    output.write_text(json.dumps({"pvlib_version": pvlib.__version__, "cases": cases},
                                 indent=2, allow_nan=False) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
