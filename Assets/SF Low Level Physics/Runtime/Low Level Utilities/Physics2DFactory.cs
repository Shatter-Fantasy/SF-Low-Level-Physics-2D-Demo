using AOT;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;


namespace SF.PhysicsLowLevel
{
    
    /// <summary>
    /// Factory class to helps create physic shapes and physics bodies by removing the need for a lot of boiler plate code.
    /// </summary>
    [BurstCompile]
    public static class Physics2DFactory
    {
#region Create Body Methods

        //[BurstCompile]
        //[MonoPInvokeCallback()]
        public static void CreateBody(
            in Unity.U2D.Physics.PhysicsBodyDefinition bodyDefinition,
            in Unity.U2D.Physics.PolygonGeometry geometry,
            in Unity.U2D.Physics.PhysicsShapeDefinition shapeDefinition,
            out Unity.U2D.Physics.PhysicsBody body)
        {
            var world = Unity.U2D.Physics.PhysicsWorld.defaultWorld;
            body = Unity.U2D.Physics.PhysicsBody.Create(world:world, definition: bodyDefinition);

            if (!body.isValid)
                return;

            body.CreateShape(geometry, shapeDefinition);
        }
        
        //[BurstCompile]
        //[MonoPInvokeCallback()]
        public static void CreateBody(
            in Unity.U2D.Physics.PhysicsBodyDefinition bodyDefinition,
            in Unity.U2D.Physics.CircleGeometry geometry,
            in Unity.U2D.Physics.PhysicsShapeDefinition shapeDefinition,
            out Unity.U2D.Physics.PhysicsBody body)
        {
            var world = Unity.U2D.Physics.PhysicsWorld.defaultWorld;
            body = Unity.U2D.Physics.PhysicsBody.Create(world:world, definition: bodyDefinition);

            if (!body.isValid)
                return;

            body.CreateShape(geometry, shapeDefinition);
        }

        //[BurstCompile]
        //[MonoPInvokeCallback()]
        public static void BatchCreateBodies(
            int bodyCount,
            in Unity.U2D.Physics.PhysicsBodyDefinition bodyDefinition,
            in Unity.U2D.Physics.PhysicsWorld world,
            in Unity.U2D.Physics.PhysicsShapeDefinition shapeDefinition,
            in NativeArray<Unity.U2D.Physics.PolygonGeometry> geometryArray,
            ref NativeArray<Unity.U2D.Physics.PhysicsBody> bodies,
            object callbackTarget = null)
        {
            bodies = world.CreateBodyBatch(bodyDefinition, bodyCount);
            
            for (int i = 0; i < bodyCount; i++)
            {
                var body     = bodies[i];
                var geometry = geometryArray[i];

                if(!body.isValid)
                    continue;
                
                var shape = body.CreateShape(geometry, shapeDefinition);
                shape.callbackTarget = callbackTarget;
            }
        }
#endregion

        /// <summary>
        /// Creates the geometry for a fragment mask used in <see cref="PhysicsDestructor.FragmentResult"/> 
        /// </summary>
        /// <param name="maskShape"></param>
        public static NativeArray<Unity.U2D.Physics.PolygonGeometry> CreateFragmentMask(
                in Unity.U2D.Physics.PhysicsShape maskShape
            )
        {
            Unity.U2D.Physics.PhysicsComposer composer = Unity.U2D.Physics.PhysicsComposer.Create();
            
            switch (maskShape.shapeType)
            {
                case Unity.U2D.Physics.PhysicsShape.ShapeType.Circle :
                    composer.AddLayer(maskShape.circleGeometry, maskShape.transform);
                    break;
                case Unity.U2D.Physics.PhysicsShape.ShapeType.Capsule:
                    composer.AddLayer(maskShape.capsuleGeometry, maskShape.transform);
                    break;
                case Unity.U2D.Physics.PhysicsShape.ShapeType.Polygon:
                    composer.AddLayer(maskShape.polygonGeometry, Unity.U2D.Physics.PhysicsTransform.identity);
                    break;
            }

            var fragmentGeometryMask = composer.CreatePolygonGeometry(Vector2.one, Allocator.Persistent);
            composer.Destroy();
            return fragmentGeometryMask;
        }
        
        /// <summary>
        /// Creates the geometry for a fragment mask used in <see cref="PhysicsDestructor.FragmentResult."/> 
        /// </summary>
        /// <param name="maskShapes"></param>
        /// <param name="fragmentGeometryMask"></param>
        //[BurstCompile]
        public static void CreateFragmentMask(
            in NativeArray<Unity.U2D.Physics.PhysicsShape> maskShapes,
            ref NativeArray<Unity.U2D.Physics.PolygonGeometry> fragmentGeometryMask
            )
        {
            Unity.U2D.Physics.PhysicsComposer composer = Unity.U2D.Physics.PhysicsComposer.Create();

            for (int i = 0; i < maskShapes.Length; i++)
            {
                switch (maskShapes[i].shapeType)
                {
                    case Unity.U2D.Physics.PhysicsShape.ShapeType.Circle :
                        composer.AddLayer(maskShapes[i].circleGeometry, maskShapes[i].transform);
                        break;
                    case Unity.U2D.Physics.PhysicsShape.ShapeType.Capsule:
                        composer.AddLayer(maskShapes[i].capsuleGeometry, maskShapes[i].transform);
                        break;
                    case Unity.U2D.Physics.PhysicsShape.ShapeType.Polygon:
                        composer.AddLayer(maskShapes[i].polygonGeometry, Unity.U2D.Physics.PhysicsTransform.identity);
                        break;
                }
            }

            fragmentGeometryMask = composer.CreatePolygonGeometry(Vector2.one, Allocator.Persistent);
            composer.Destroy();
        }
        
        
        public static void CreateFragmentBodies(
            in Unity.U2D.Physics.PhysicsDestructor.FragmentResult fragmentResult,
            in Unity.U2D.Physics.PhysicsBodyDefinition fragmentBodyDefinition,
            in Unity.U2D.Physics.PhysicsWorld world,
            in Unity.U2D.Physics.PhysicsShapeDefinition fragmentShapeDefinition)
        {
            int fragmentCount = fragmentResult.brokenGeometry.Length;
            
            if (fragmentCount < 1)
                return;
            
            NativeArray<Unity.U2D.Physics.PhysicsBody>     bodies        = new NativeArray<Unity.U2D.Physics.PhysicsBody>(fragmentCount, Allocator.Temp);
            
            BatchCreateBodies(fragmentCount, fragmentBodyDefinition,
                world, fragmentShapeDefinition,
                fragmentResult.brokenGeometry, ref bodies);    
            
            bodies.Dispose();
        }
    }
}
