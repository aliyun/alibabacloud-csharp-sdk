// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetIpcDeviceInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of device identification information.</para>
        /// </summary>
        [NameInMap("DeviceInfos")]
        [Validation(Required=false)]
        public List<GetIpcDeviceInfoResponseBodyDeviceInfos> DeviceInfos { get; set; }
        public class GetIpcDeviceInfoResponseBodyDeviceInfos : TeaModel {
            /// <summary>
            /// <para>The capability. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>understand: Understanding.</description></item>
            /// <item><description>understand-reid: Understanding with ReID.</description></item>
            /// <item><description>search: Search.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>understand</para>
            /// </summary>
            [NameInMap("Capability")]
            [Validation(Required=false)]
            public string Capability { get; set; }

            /// <summary>
            /// <para>The device ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d123</para>
            /// </summary>
            [NameInMap("DeviceId")]
            [Validation(Required=false)]
            public string DeviceId { get; set; }

            /// <summary>
            /// <para>The expiration time in UTC. Format: yyyy-MM-ddTHH:mm:ssZ.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2017-02-11T12:00:00Z</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public string ExpireTime { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>11-DB8D-4A9A-875B-275798</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>78</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
