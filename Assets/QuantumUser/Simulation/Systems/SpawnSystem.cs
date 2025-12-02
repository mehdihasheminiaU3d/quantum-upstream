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
                SpawnEntity(frame, ref filter, input);
            }
        }

        private void SpawnEntity(Frame frame, ref Filter filter, Quantum.Input* input)
        {
            // Spawn a dedicated crate prototype by its EntityPrototype Guid
            // if (!AssetGuid.TryParse("14850F6F9DD84CE1", out var crateGuid, includeBrackets: false))
            var prototype = input->SpawnPrototype;
            if (prototype.IsValid == false)
            {
                return;
            }

            var newEntity = frame.Create(prototype);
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