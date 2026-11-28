// Generated from the fishing weight/chance tables. Maximum includes the 50% hotspot bonus.
// Only explicit gameplay variants share tournament targets. Their actual catch
// weights score at the same 100 points/kg; no variant multiplier is applied.
export const tournamentSpeciesId = id => ({4:5,20:19,23:22,26:24,29:28,34:33,55:66,56:64,57:67,58:65,59:65,60:63,69:68})[id] ?? id;
export const tournamentTargets = island => island.fish.filter(f => tournamentSpeciesId(f.id)===f.id);
export const tournamentIslands = [
  {
    "id": 0,
    "name": "Suncrest Reef",
    "fish": [
      {
        "id": 6,
        "name": "Yellow Goatfish",
        "maxKg": 3.3000000000000003
      },
      {
        "id": 7,
        "name": "Black Spot Goatfish",
        "maxKg": 2.7
      },
      {
        "id": 41,
        "name": "Blue Tang",
        "maxKg": 0.9235503540000001
      },
      {
        "id": 33,
        "name": "Emperor Angelfish",
        "maxKg": 2.037861402
      },
      {
        "id": 34,
        "name": "Juvenile Emperor Angelfish",
        "maxKg": 2.037861402
      },
      {
        "id": 31,
        "name": "Picasso Triggerfish",
        "maxKg": 0.8400000000000001
      },
      {
        "id": 32,
        "name": "Titan Triggerfish",
        "maxKg": 16.98
      },
      {
        "id": 42,
        "name": "Dussumieri Tang",
        "maxKg": 5.709815301
      },
      {
        "id": 35,
        "name": "Panther Grouper",
        "maxKg": 10.689598569000001
      },
      {
        "id": 37,
        "name": "Blue Lined Grouper",
        "maxKg": 0.5246888115
      },
      {
        "id": 36,
        "name": "Coral Grouper",
        "maxKg": 2.517108639
      },
      {
        "id": 39,
        "name": "Napoleon Wrasse",
        "maxKg": 233.4903001875
      }
    ]
  },
  {
    "id": 1,
    "name": "Brinebreak Isle",
    "fish": [
      {
        "id": 27,
        "name": "Winter Flounder",
        "maxKg": 2.312807184
      },
      {
        "id": 10,
        "name": "Black Sea Bass",
        "maxKg": 4.800000000000001
      },
      {
        "id": 12,
        "name": "Spotted Sand Bass",
        "maxKg": 4.800000000000001
      },
      {
        "id": 2,
        "name": "Sea Bass",
        "maxKg": 11.52
      },
      {
        "id": 11,
        "name": "Striped Bass",
        "maxKg": 42.0
      },
      {
        "id": 14,
        "name": "Greater Amberjack",
        "maxKg": 27.0
      },
      {
        "id": 40,
        "name": "White Skate",
        "maxKg": 2.312807184
      },
      {
        "id": 29,
        "name": "Leopard Stingray",
        "maxKg": 2.312807184
      },
      {
        "id": 28,
        "name": "Roughtail Stingray",
        "maxKg": 2.312807184
      }
    ]
  },
  {
    "id": 2,
    "name": "Deep Ocean",
    "fish": [
      {
        "id": 0,
        "name": "Blue Mackerel",
        "maxKg": 7.5
      },
      {
        "id": 3,
        "name": "Yellowtail",
        "maxKg": 21.9375
      },
      {
        "id": 5,
        "name": "Yellowfin Tuna",
        "maxKg": 94.5
      },
      {
        "id": 8,
        "name": "Bigeye Tuna",
        "maxKg": 135.0
      },
      {
        "id": 9,
        "name": "Bonito",
        "maxKg": 16.875
      },
      {
        "id": 10,
        "name": "Black Sea Bass",
        "maxKg": 6.75
      },
      {
        "id": 13,
        "name": "Albacore",
        "maxKg": 67.5
      },
      {
        "id": 15,
        "name": "Blacktip Shark",
        "maxKg": 45.0
      },
      {
        "id": 19,
        "name": "Mako Shark",
        "maxKg": 225.0
      }
    ]
  },
  {
    "id": 3,
    "name": "Bluewater Cay",
    "fish": [
      {"id": 3, "name": "Yellowtail", "maxKg": 21.9375},
      {"id": 15, "name": "Blacktip Shark", "maxKg": 45.0},
      {
        "id": 0,
        "name": "Blue Mackerel",
        "maxKg": 6.0
      },
      {
        "id": 5,
        "name": "Yellowfin Tuna",
        "maxKg": 67.5
      },
      {
        "id": 8,
        "name": "Bigeye Tuna",
        "maxKg": 90.0
      },
      {
        "id": 9,
        "name": "Bonito",
        "maxKg": 15.0
      },
      {
        "id": 13,
        "name": "Albacore",
        "maxKg": 52.5
      },
      {
        "id": 19,
        "name": "Mako Shark",
        "maxKg": 225.0
      },
      {
        "id": 24,
        "name": "Bluefin Trevally",
        "maxKg": 82.5
      },
      {
        "id": 25,
        "name": "Golden Trevally",
        "maxKg": 82.5
      },
      {
        "id": 26,
        "name": "Giant Trevally",
        "maxKg": 148.5
      }
    ]
  },
  {
    "id": 4,
    "name": "Snapper Island",
    "fish": [
      {
        "id": 16,
        "name": "Yellowtail Snapper",
        "maxKg": 6.1499999999999995
      },
      {
        "id": 30,
        "name": "Mahogany Snapper",
        "maxKg": 6.1499999999999995
      },
      {
        "id": 1,
        "name": "Red Snapper",
        "maxKg": 4.800000000000001
      },
      {
        "id": 17,
        "name": "Mutton Snapper",
        "maxKg": 9.75
      },
      {
        "id": 21,
        "name": "Mangrove Snapper",
        "maxKg": 15.75
      },
      {
        "id": 38,
        "name": "Nassau Grouper",
        "maxKg": 37.5
      },
      {
        "id": 22,
        "name": "Blackfin Barracuda",
        "maxKg": 45.0
      },
      {
        "id": 23,
        "name": "Great Barracuda",
        "maxKg": 72.0
      },
      {
        "id": 18,
        "name": "Blacktip Reef Shark",
        "maxKg": 27.0
      }
    ]
  },
  {
    // For map-wide catch validation. Windgrove is not a standalone tournament destination.
    "id": 5,
    "name": "Windgrove Shoal",
    "fish": [
      {"id": 44, "name": "Black Marlin", "maxKg": 1125},
      {"id": 45, "name": "Mahi Mahi", "maxKg": 60},
      {"id": 46, "name": "Blue Mahi Mahi", "maxKg": 60},
      {"id": 47, "name": "Roosterfish", "maxKg": 75},
      {"id": 48, "name": "Rainbow Runner", "maxKg": 25.575},
      {"id": 49, "name": "Queenfish", "maxKg": 24},
      {"id": 50, "name": "Spanish Mackerel", "maxKg": 8.835},
      {"id": 51, "name": "Golden Pompano", "maxKg": 4.35},
      {"id": 52, "name": "Striped Marlin", "maxKg": 180},
      {"id": 53, "name": "Queensland Grouper", "maxKg": 270},
      {"id": 54, "name": "Potato Grouper", "maxKg": 165}
    ]
  },
  {
    // Oceanix catches can count in the map-wide total-weight tournament.
    "id": 6,
    "name": "Oceanix Datacenter",
    "fish": [
      {"id": 55, "name": "Ultraviolet Panther Grouper", "maxKg": 15},
      {"id": 56, "name": "Chloro-Cell Titan Triggerfish", "maxKg": 18},
      {"id": 57, "name": "Ember Core Barracuda", "maxKg": 72},
      {"id": 58, "name": "Magma Volt Coral Grouper", "maxKg": 15},
      {"id": 59, "name": "Cybernetic Coral Grouper", "maxKg": 15},
      {"id": 60, "name": "Aurelia Mangrove Snapper", "maxKg": 15.75},
      {"id": 61, "name": "Chrono Reef Shark", "maxKg": 45},
      {"id": 62, "name": "Crimson Cybros Mako Shark", "maxKg": 225},
      {"id": 63, "name": "Synthetic Mangrove Snapper", "maxKg": 15.75},
      {"id": 64, "name": "Synthetic Titan Triggerfish", "maxKg": 18},
      {"id": 65, "name": "Synthetic Coral Grouper", "maxKg": 15},
      {"id": 66, "name": "Synthetic Panther Grouper", "maxKg": 15},
      {"id": 67, "name": "Synthetic Great Barracuda", "maxKg": 72},
      {"id": 68, "name": "Synthetic Striped Bass", "maxKg": 84.375},
      {"id": 69, "name": "Neon Circuit Striped Bass", "maxKg": 84.375},
      {"id": 70, "name": "Prismatic Roughtail Stingray", "maxKg": 540}
    ]
  }
];
