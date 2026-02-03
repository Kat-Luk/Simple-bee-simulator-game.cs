# Simple bee simulation game (with an easter egg :D)

## How to Play

1. **Choose your bee role:**
   - Queen: 8 starting energy
   - Worker: 5 starting energy  
   - Drone: 0 starting energy
   - Custom: 3 starting energy

2. **Choose your favorite flower:**
   - Dandelion: 70% for 0 pollen, 30% for 3-6 pollen (ajaj playng with fire!)
   - Snowdrop: 50% for 0-1 pollen, 50% for 2-3 pollen (balnced life is great...)
   - Crocus: 90% for 3 pollen, 10% for 0-2 pollen (playing safe aren't you)
   - Custom: Always 1 pollen

3. **Choose your color** 
   - 🔴 **Easter egg**: Type "red" to unlock the Mega-Bee!

4. **Take actions (10 total):**
   - `pollinate` - Costs 0.5 energy, collect pollen (case insensitive!)
   - `rest` - Costs 1 honey, gain 1 energy (max 10)
   - `make honey` - Costs 3 energy + 3 pollen, gain 1 honey (or 3 if red bee!)
   - `status` - Check your current energy, pollen, and honey (doesn't use an action!)
   - `exit` - End game early and see your stats

## Easter Egg Details :3

The **Red Mega-Bee** is a special bee class that:
- Uses inheritance (`MegaBee : Bee`)
- Overrides the `MakeHoney()` method
- Produces 3 honey instead of 1 (same cost)
- Shows red colored messages //in progress
- Is triggered by typing "red" when asked for color

This demonstrates object-oriented programming concepts:
- Inheritance
- Virtual/Override methods
- Polymorphism

## Files Included

```
├── Deti.cs          - Main game code
├── c#.csproj        - Project configuration
├── c#.sln           - Visual Studio solution
└── README.md        - This file
```

## How to Run

**Option 1: Visual Studio**
- Double-click `c#.sln`
- Press F5

**Option 2: Command Line**
```bash
dotnet run
```

Enjoy your bee experience!