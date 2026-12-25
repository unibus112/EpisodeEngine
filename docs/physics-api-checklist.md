# PhysX 3D API checklist

Target: at least 50% of the frozen Unity 6.0 (6000.0) public 3D physics API inventory, measured by verified members. This checklist is a work queue, not yet the frozen denominator.

## Counting

- Inventory documented public members per declaring type, counting each overload and each property once. Count enum fields individually; count documented physics callbacks by signature. Exclude inherited duplicates and generic Object/Component infrastructure.
- Include unimplemented 3D features in the denominator. Exclude Physics2D and editor-only APIs. Record the upstream version and signatures before reporting a percentage.
- A member counts only after source compatibility and runtime behavior tests pass. No-op stubs do not count. Status: started; verified coverage not yet measured.

## Checklist

- [ ] Runtime: PhysX dependency and native world lifecycle; fixed-step accumulator; Time.fixedDeltaTime; private FixedUpdate; transform synchronization; cleanup on scene teardown.
- [ ] Rigidbody: mass, useGravity, isKinematic, linearVelocity, angularVelocity, position, rotation, damping, constraints, interpolation, collisionDetectionMode, AddForce, AddTorque, AddForceAtPosition, MovePosition, MoveRotation, Sleep, WakeUp, IsSleeping.
- [ ] Colliders: Collider, BoxCollider, SphereCollider, CapsuleCollider, MeshCollider, compound shapes, PhysicsMaterial; size, center, bounds, enabled, isTrigger, attachedRigidbody and closest-point tests.
- [ ] Events: OnCollisionEnter/Stay/Exit, OnTriggerEnter/Stay/Exit, contact data; dispatch after native simulation and pose synchronization.
- [ ] Queries: Raycast, Linecast, BoxCast, SphereCast, CapsuleCast, OverlapBox/Sphere/Capsule, CheckBox/Sphere/Capsule; inventory individual overloads including All and NonAlloc, layer masks and trigger options.
- [ ] World: Physics.gravity, PhysicsScene, Simulate, SyncTransforms, layer collision matrix and IgnoreCollision.
- [ ] Joints and controllers: Joint, FixedJoint, HingeJoint, SpringJoint, ConfigurableJoint, CharacterController.
- [ ] Inventory remaining 3D APIs, including wheel, cloth and articulation APIs; mark unsupported members explicitly.
- [ ] Acceptance: falling box settles, all four ForceMode variants match expected delta-v, queries respect filters, collision callbacks tolerate object destruction, and native actors are released on teardown.

## Initial implementation

`PhysicsEnums.cs` defines ForceMode and QueryTriggerInteraction. Their numeric values are public API contracts, not native PhysX enum ordinals; the bridge must translate explicitly. No simulation or query behavior is implemented by this commit.
