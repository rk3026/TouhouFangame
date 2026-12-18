# PoolManager.gd - Godot Autoload
# Converted from MonoGame PoolManager

extends Node

# Object pool for bullets, enemies, particles
var _object_pools := {}  # type -> Array of Node2D

func _ready():
    pass

func create_pool(pool_type: String, size: int):
    if not _object_pools.has(pool_type):
        _object_pools[pool_type] = []
    for _ in range(size):
        match pool_type:
            "bullet": var bullet := BulletScene.instance()
            "enemy": var enemy := EnemyScene.instance()
            "particle": var particle := Particle2DScene.instance()
            default: var obj := Node2D.new()
        _object_pools[pool_type].append(obj)
        add_child(obj)
        obj.hide()

func get_object(pool_type: String, position: Vector2, rotation: float = 0.0) -> Node2D:
    var pool := _object_pools.get(pool_type, [])
    if pool.size() > 0:
        var obj := pool.remove_at(0)
        obj.position = position
        obj.rotation = rotation
        obj.show()
        return obj
    # Create new if pool empty
    match pool_type:
        "bullet": var bullet := BulletScene.instance()
        "enemy": var enemy := EnemyScene.instance()
        "particle": var particle := Particle2DScene.instance()
        default: var obj := Node2D.new()
    obj.position = position
    obj.rotation = rotation
    obj.show()
    return obj

func return_object(pool_type: String, obj: Node2D):
    var pool := _object_pools.get(pool_type, [])
    obj.hide()
    pool.append(obj)

func clear_pool(pool_type: String):
    var pool := _object_pools.get(pool_type, [])
    for obj in pool:
        obj.free()
    _object_pools[pool_type] = []
