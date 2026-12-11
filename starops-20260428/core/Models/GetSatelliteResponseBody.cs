// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class GetSatelliteResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0E5B3C2A-1D4F-4A6B-8C9D-7E1F2A3B4C5D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The detailed information about the environment agent, including the binding token.</para>
        /// </summary>
        [NameInMap("satellite")]
        [Validation(Required=false)]
        public GetSatelliteResponseBodySatellite Satellite { get; set; }
        public class GetSatelliteResponseBodySatellite : TeaModel {
            /// <summary>
            /// <para>The creation time. The time is in ISO 8601 format (UTC) and accurate to seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-13T08:00:00Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the environment agent. If not set, this field is an empty string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Environment agent in the production network</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the environment agent (Satellite).</para>
            /// 
            /// <b>Example:</b>
            /// <para>sat-0123456789abcdef</para>
            /// </summary>
            [NameInMap("satelliteId")]
            [Validation(Required=false)]
            public string SatelliteId { get; set; }

            /// <summary>
            /// <para>The name of the environment agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prod-network</para>
            /// </summary>
            [NameInMap("satelliteName")]
            [Validation(Required=false)]
            public string SatelliteName { get; set; }

            /// <summary>
            /// <para>The binding token. The token is in the format of st- followed by 32 lowercase hexadecimal characters. It is used to bind an environment agent to a machine. Anyone with this token can bind a machine to this environment agent, so keep it secure. After a machine is unbound, you can use the same token to bind a new machine.</para>
            /// 
            /// <b>Example:</b>
            /// <para>st-0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("token")]
            [Validation(Required=false)]
            public string Token { get; set; }

            /// <summary>
            /// <para>The last update time. The time is in ISO 8601 format (UTC) and accurate to seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-13T08:00:00Z</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

    }

}
