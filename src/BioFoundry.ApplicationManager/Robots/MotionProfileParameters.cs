using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Robots
{
    public class MotionProfileParameters : MotionProfile
    {
        public MotionProfile Profile { get; set; }

        public bool IsStraight { get; set; }

        public bool Blend { get; set; }

        public MotionProfileParameters(MotionProfile profile, bool straight, bool blend)
        {
            Profile = profile;
            base.Acceleration = profile.Acceleration;
            base.Name = profile.Name;
            base.Velocity = profile.Velocity;
            base.Deceleration = profile.Deceleration;
            base.Straight = profile.Straight;
            IsStraight = straight;
            Blend = blend;
        }
    }
}
