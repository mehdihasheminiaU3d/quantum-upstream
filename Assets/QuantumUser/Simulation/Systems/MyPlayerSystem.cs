namespace Quantum
{
    using Photon.Deterministic;

    public unsafe class MyPlayerSystem : SystemMainThreadFilter<MyPlayerSystem.Filter>, ISignalOnPlayerAdded
    {
        public override void Update(Frame frame, ref Filter filter)
        {
            var playerIndex = (int)filter.PlayerLink->Player;
            if (playerIndex < 0 || playerIndex >= Input.MAX_COUNT)
            {
                return;
            }
            
            Input* input = frame.GetPlayerInput(filter.PlayerLink->Player);
            filter.PhysicsBody->AddForce(input->MyDirection * 10);
        }

        public struct Filter
        {
            public EntityRef Entity;
            public MyPlayerLink* PlayerLink;
            public PhysicsBody3D* PhysicsBody;
        }

        public void OnPlayerAdded(Frame f, PlayerRef player, bool firstTime)
        {
            var playerData = f.GetPlayerData(player);
            var playerEntity = f.Create(playerData.PlayerAvatar);
            MyPlayerLink* playerLink = f.Unsafe.GetPointer<MyPlayerLink>(playerEntity);
            playerLink->Player = player;
        }
    }
}
