import json
import os
from dataclasses import dataclass, asdict

CONFIG_FILE = "config.json"

@dataclass
class AppConfig:
    color_mode: int = 0
    selected_color: str = "#FFFFFF"
    tolerance: int = 30
    edge_erosion: int = 1
    same_folder: bool = True
    overwrite: bool = False

    @staticmethod
    def load() -> 'AppConfig':
        try:
            if os.path.exists(CONFIG_FILE):
                with open(CONFIG_FILE, "r") as f:
                    data = json.load(f)
                    return AppConfig(**data)
        except Exception as e:
            print(f"Config load error: {e}")
        return AppConfig()

    def save(self):
        try:
            with open(CONFIG_FILE, "w") as f:
                json.dump(asdict(self), f, indent=4)
        except Exception as e:
            print(f"Config save error: {e}")
