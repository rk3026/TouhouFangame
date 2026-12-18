# EntityDataGenerator.gd - Godot Autoload
# Converted from MonoGame EntityDataGenerator (Facade pattern)

extends Node

# Facade that provides simplified access to multiple generator classes
# Original MonoGame: EntityDataGenerator class acts as simplified interface
# to EntityDataGenerators/BossDataGenerator, CharacterDataGenerator, etc.

var _boss_generator := null
var _character_generator := null
var _grunt_generator := null
var _collectible_generator := null
var _level_generator := null
var _wave_generator := null

func _ready():
    # Initialize all sub-generators (PackedScene or Resource equivalents)
    _boss_generator = BossDataGenerator.new()
    _character_generator = CharacterDataGenerator.new()
    _grunt_generator = GruntDataGenerator.new()
    _collectible_generator = CollectibleDataGenerator.new()
    _level_generator = LevelDataGenerator.new()
    _wave_generator = WaveDataGenerator.new()

    # Register default patterns/data
    register_default_generators()

func register_default_generators():
    # Load original JSON data files for data generation
    # These replace the original MonoGame DataAccess loaders

    # Character data: Reimu, Marisa, Sakuya
    var chars_dir := "res://Data/Characters"
    if Directory.exists(chars_dir):
        var char_files := Directory.get_files(chars_dir)
        for f in char_files:
            if f.endswith(".json"):
                var name := base.file_get_extension(f).capitalize()
                _character_generator.load_character(name, chars_dir + "/" + f)

    # Enemy data
    var enemies_dir := "res://Data/Enemies"
    if Directory.exists(enemies_dir):
        var enemy_file := enemies_dir + "/EnemyData.json"
        if File.exists(enemy_file):
            _boss_generator.load_enemy_data(enemy_file)

    # Bullet patterns
    var patterns_dir := "res://Data/BulletPatterns"
    if Directory.exists(patterns_dir):
        var pattern_files := Directory.get_files(patterns_dir)
        for f in pattern_files:
            if f.endswith(".json"):
                var name := base.file_get_extension(f).capitalize()
                _boss_generator.load_bullet_pattern(name, patterns_dir + "/" + f)

    # Level data
    var levels_dir := "res://Data/Levels"
    if Directory.exists(levels_dir):
        # Levels
        var level_file := levels_dir + "/levels.json"
        if File.exists(level_file):
            _level_generator.load_levels(level_file)
        # Waves
        var wave_file := levels_dir + "/waves.json"
        if File.exists(wave_file):
            _wave_generator.load_waves(wave_file)
        # Weapons
        var weapon_file := levels_dir + "/weapons.json"
        if File.exists(weapon_file):
            _level_generator.load_weapons(weapon_file)
        # Loot tables
        var loot_file := levels_dir + "/loots.json"
        if File.exists(loot_file):
            _level_generator.load_loot_tables(loot_file)

func get_character_data(character_name: String) -> Dictionary:
    return _character_generator.get_data(character_name)

func get_boss_data(boss_name: String) -> Dictionary:
    return _boss_generator.get_data(boss_name)

func get_grunt_data(grunt_type: String) -> Dictionary:
    return _grunt_generator.get_data(grunt_type)

func get_collectible_data(collectible_type: String) -> Dictionary:
    return _collectible_generator.get_data(collectible_type)

func get_level_data(level_name: String) -> Dictionary:
    return _level_generator.get_data(level_name)

func get_wave_data(wave_number: int) -> Dictionary:
    return _wave_generator.get_data(wave_number)

# Original MonoGame EntityDataGenerator methods converted
# - GetCharacterData(character_name) → Dictionary
# - GetBossData(boss_name) → Dictionary
# - GetGruntData(grunt_type) → Dictionary
# - GetCollectibleData(collectible_type) → Dictionary
# - GetLevelData(level_name) → Dictionary
# - GetWaveData(wave_number) → Dictionary

func generate_test_entities(count: int = 10) -> Array:
    # Generate test entities using all generators
    var entities := []
    for i in range(count):
        var type := i % 6
        match type:
            0: var data := _character_generator.get_data("Reimu")
                 entities.append({"type": "character", "data": data})
            1: var data := _character_generator.get_data("Marisa")
                 entities.append({"type": "character", "data": data})
            2: var data := _character_generator.get_data("Sakuya")
                 entities.append({"type": "character", "data": data})
            3: var data := _boss_generator.get_data("TestBoss")
                 entities.append({"type": "boss", "data": data})
            4: var data := _grunt_generator.get_data("Grunt")
                 entities.append({"type": "grunt", "data": data})
            5: var data := _collectible_generator.get_data("PowerUp")
                 entities.append({"type": "collectible", "data": data})
    return entities