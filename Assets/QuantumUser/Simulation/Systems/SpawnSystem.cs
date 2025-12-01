using System;

namespace Quantum
{
    using Photon.Deterministic;

    public unsafe class SpawnSystem : SystemMainThreadFilter<SpawnSystem.Filter>
    {
        public override void Update(Frame frame, ref Filter filter)
        {
            var playerIndex = (int)filter.PlayerLink->Player;
            if (playerIndex < 0 || playerIndex >= Input.MAX_COUNT)
            {
                return;
            }
            
            var input = frame.GetPlayerInput(filter.PlayerLink->Player);
            if (input->SpawnRequested)
            {
                SpawnEntity(frame, ref filter);
            }
        }

        private void SpawnEntity(Frame frame, ref Filter filter)
        {
            // Spawn a dedicated crate prototype by its EntityPrototype Guid
            if (!AssetGuid.TryParse("14850F6F9DD84CE1", out var crateGuid, includeBrackets: false))
            {
                return;
            }

            var cratePrototype = new AssetRef<EntityPrototype>(crateGuid);
            var newEntity = frame.Create(cratePrototype);
            var sourceTransform = frame.Unsafe.GetPointer<Transform3D>(filter.Entity);
            var spawnedTransform = frame.Unsafe.GetPointer<Transform3D>(newEntity);

            if (sourceTransform != null && spawnedTransform != null)
            {
                spawnedTransform->Position = sourceTransform->Position + new FPVector3(FP._0, FP._0, FP._1);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public MyPlayerLink* PlayerLink;
            public Transform3D* Transform;
        }
    }
}