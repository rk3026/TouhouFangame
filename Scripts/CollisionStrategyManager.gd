# CollisionStrategyManager.gd - Godot Autoload
# Converted from MonoGame ICollisionStrategy + CollisionStrategyComponent

extends Node

# Strategy pattern for collision responses
# Original MonoGame: ICollisionStrategy interface + implementations
# (BulkStrategy, FineStrategy, etc.) + CollisionStrategyComponent

var _strategy_cache := {}

enum StrategyType { BULK, FINE, POINT, CIRCLE, RECT }

func _ready():
    pass

func set_strategy(strategy_type: StrategyType, callback):
    var key := strategy_type.to_string()
    _strategy_cache[key] = callback
    push_ok

func check_collision(a: Node2D, b: Node2D) -> bool:
    var strategy := _strategy_cache.get("bulk", null)
    if strategy:
        return strategy(a, b)

    # Default collision based on shapes
    var collision := false

    # Get bounding boxes
    var a_rect := get_node_rect(a)
    var b_rect := get_node_rect(b)

    if a_rect and b_rect:
        collision = a_rect.overlaps(b_rect)

    return collision

func get_node_rect(node: Node2D) -> Rectangle2D:
    # Get global position and size
    var pos := node.global_position
    var scale := node.global_scale
    var size := node.size

    if size.width > 0 and size.height > 0:
        return Rectangle2D(pos.x - (size.width / 2) * scale.x,
                          pos.y - (size.height / 2) * scale.y,
                          size.width * abs(scale.x),
                          size.height * abs(scale.y))
    return null

# Original MonoGame ICollisionStrategy implementations converted
# - BulkStrategy: fast collision check for large numbers of bullets
# - FineStrategy: precise collision for player/enemy hitboxes
# - PointStrategy: point-to-rectangle collision
# - CircleStrategy: circle-to-circle or circle-to-rectangle collision
# - RectStrategy: rectangle-to-rectangle collision

func register_strategy(strategy_type: StrategyType, func):
    _strategy_cache[strategy_type.to_string()] = func

func get_strategy(strategy_type: StrategyType) -> callable:
    return _strategy_cache.get(strategy_type.to_string(), null)

# Convenience strategies

func strategy_bulk(a: Node2D, b: Node2D) -> bool:
    # Fast collision: simple AABB overlap
    return check_collision(a, b)

func strategy_fine(a: Node2D, b: Node2D) -> bool:
    # Precise collision: check with offset/size adjustments
    var a_rect := get_node_rect(a)
    var b_rect := get_node_rect(b)
    if a_rect and b_rect:
        # Shrink one rect for "grazing" detection
        var shrink := 2.0
        var a_shrunk := Rectangle2D(a_rect.position.x + shrink, a_rect.position.y + shrink,
                                     a_rect.size.width - shrink * 2, a_rect.size.height - shrink * 2)
        return a_shrunk.overlaps(b_rect)
    return false

func strategy_point(a: Node2D, b: Node2D) -> bool:
    # Point collision: check if point is inside rectangle
    var a_rect := get_node_rect(b)  # Check if a's position is inside b
    if a_rect:
        return a.positionInsideRect(a_rect)
    return false

func strategy_circle(a: Node2D, b: Node2D) -> bool:
    # Circle collision: distance-based
    var pos_a := a.global_position
    var pos_b := b.global_position
    var distance := pos_a.distance_to(pos_b)
    var radius_a := (a.size.width / 2) * max(a.global_scale.x, a.global_scale.y)
    var radius_b := (b.size.width / 2) * max(b.global_scale.x, b.global_scale.y)
    return distance <= (radius_a + radius_b)

func strategy_rect(a: Node2D, b: Node2D) -> bool:
    # Rectangle collision: AABB
    var a_rect := get_node_rect(a)
    var b_rect := get_node_rect(b)
    if a_rect and b_rect:
        return a_rect.overlaps(b_rect)
    return false