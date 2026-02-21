using Unity.Collections;
using Unity.Jobs;


namespace SF.PhysicsLowLevel
{
    // Not actually possible to do.
    // PhysicsBody_CreateBatch only can be called from the main from.
    public struct CreateBodiesJob : IJob
    {
        [ReadOnly] public Unity.U2D.Physics.PhysicsBodyDefinition BodyDefinition;
        [ReadOnly] public Unity.U2D.Physics.PhysicsShapeDefinition ShapeDefinition;
        [ReadOnly] public Unity.U2D.Physics.PhysicsWorld World;
        
        [ReadOnly] public NativeArray<Unity.U2D.Physics.PolygonGeometry> GeometryArray;
        
        public NativeArray<Unity.U2D.Physics.PhysicsBody> Bodies;
        
        public void Execute()
        {
            var bodyCount = Bodies.Length;
            // PhysicsBody_CreateBatch only can be called from the main from.
            Bodies = World.CreateBodyBatch(BodyDefinition, bodyCount);
            
            for (int i = 0; i < bodyCount; i++)
            {
                var body     = Bodies[i];
                var geometry = GeometryArray[i];

                if(!body.isValid)
                    continue;
                
                var shape = body.CreateShape(geometry, ShapeDefinition);
            }
        }
    }
}
