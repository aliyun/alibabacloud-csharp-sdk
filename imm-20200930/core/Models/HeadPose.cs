// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class HeadPose : TeaModel {
        /// <summary>
        /// <para>The pitch angle of the face. Valid values range from -180 to 180 degrees. The recommended reliable range is -30 to 30 degrees.</para>
        /// 
        /// <b>Example:</b>
        /// <para>18.385589599609375</para>
        /// </summary>
        [NameInMap("Pitch")]
        [Validation(Required=false)]
        public float? Pitch { get; set; }

        /// <summary>
        /// <para>The roll angle. Valid values range from -180 to 180 degrees. The recommended reliable range is -45 to 45 degrees.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4.204030513763428</para>
        /// </summary>
        [NameInMap("Roll")]
        [Validation(Required=false)]
        public float? Roll { get; set; }

        /// <summary>
        /// <para>The yaw angle of the face. Valid values range from -180 to 180 degrees. The recommended reliable range is -80 to 80 degrees.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2.4945924282073975</para>
        /// </summary>
        [NameInMap("Yaw")]
        [Validation(Required=false)]
        public float? Yaw { get; set; }

    }

}
