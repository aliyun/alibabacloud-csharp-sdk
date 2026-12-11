// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Csas20230120.Models
{
    public class GetDeviceOnlineHeatmapResponseBody : TeaModel {
        /// <summary>
        /// <para>The minute-level heartbeat details of the user endpoint device, sorted in ascending order by minute timestamp. A maximum of one record is retained per minute for the same device. Some online minutes may only have heatmap ticks without heartbeat details. An empty array is returned if no heartbeat details exist within the query range.</para>
        /// </summary>
        [NameInMap("DeviceOnlineDetails")]
        [Validation(Required=false)]
        public List<GetDeviceOnlineHeatmapResponseBodyDeviceOnlineDetails> DeviceOnlineDetails { get; set; }
        public class GetDeviceOnlineHeatmapResponseBodyDeviceOnlineDetails : TeaModel {
            /// <summary>
            /// <para>The status of the endpoint client. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Online</b>: The client is online.</description></item>
            /// <item><description><b>Offline</b>: The client is offline.
            /// The online tick for the device in the heatmap may still be present when a device heartbeat is received.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Online</para>
            /// </summary>
            [NameInMap("AppStatus")]
            [Validation(Required=false)]
            public string AppStatus { get; set; }

            /// <summary>
            /// <para>The version number of the SASE endpoint client.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4.8.0</para>
            /// </summary>
            [NameInMap("AppVersion")]
            [Validation(Required=false)]
            public string AppVersion { get; set; }

            /// <summary>
            /// <para>The status of the client auto-login feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: In effect.</description></item>
            /// <item><description><b>Disabled</b>: Not in effect.</description></item>
            /// <item><description><b>Unprovisioned</b>: Not provisioned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Disabled</para>
            /// </summary>
            [NameInMap("AutoLoginStatus")]
            [Validation(Required=false)]
            public string AutoLoginStatus { get; set; }

            /// <summary>
            /// <para>The ID of the user endpoint device associated with the heartbeat for the minute.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2987b3e0-8108-2f99-4d18-3b4f1c1****</para>
            /// </summary>
            [NameInMap("DevTag")]
            [Validation(Required=false)]
            public string DevTag { get; set; }

            /// <summary>
            /// <para>The operating system type of the user endpoint device.</para>
            /// 
            /// <b>Example:</b>
            /// <para>windows</para>
            /// </summary>
            [NameInMap("DevType")]
            [Validation(Required=false)]
            public string DevType { get; set; }

            /// <summary>
            /// <para>The status of the data loss prevention (DLP) feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: In effect.</description></item>
            /// <item><description><b>Disabled</b>: Not in effect.</description></item>
            /// <item><description><b>Unprovisioned</b>: Not provisioned.</description></item>
            /// <item><description><b>Unauthorized</b>: Not authorized.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("DlpStatus")]
            [Validation(Required=false)]
            public string DlpStatus { get; set; }

            /// <summary>
            /// <para>The status of the anti-intrusion feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: In effect.</description></item>
            /// <item><description><b>Disabled</b>: Not in effect. This value is also returned when the online status of endpoint protection cannot be obtained.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Disabled</para>
            /// </summary>
            [NameInMap("EdrStatus")]
            [Validation(Required=false)]
            public string EdrStatus { get; set; }

            /// <summary>
            /// <para>The hostname of the user endpoint device.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DESKTOP-01</para>
            /// </summary>
            [NameInMap("Hostname")]
            [Validation(Required=false)]
            public string Hostname { get; set; }

            /// <summary>
            /// <para>The status of the Internet access feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: In effect.</description></item>
            /// <item><description><b>Disabled</b>: Not in effect.</description></item>
            /// <item><description><b>Unprovisioned</b>: Not provisioned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Disabled</para>
            /// </summary>
            [NameInMap("IaStatus")]
            [Validation(Required=false)]
            public string IaStatus { get; set; }

            /// <summary>
            /// <para>The UNIX millisecond timestamp of the start of the minute. Online records are grouped into the query date based on UTC+8.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1786239000000</para>
            /// </summary>
            [NameInMap("MinuteTs")]
            [Validation(Required=false)]
            public long? MinuteTs { get; set; }

            /// <summary>
            /// <para>The status of the network access control (NAC) feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: In effect.</description></item>
            /// <item><description><b>Disabled</b>: Not in effect.</description></item>
            /// <item><description><b>Unprovisioned</b>: Not provisioned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("NacStatus")]
            [Validation(Required=false)]
            public string NacStatus { get; set; }

            /// <summary>
            /// <para>The status of the private network access feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: In effect.</description></item>
            /// <item><description><b>Disabled</b>: Not in effect.</description></item>
            /// <item><description><b>Unprovisioned</b>: Not provisioned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("PaStatus")]
            [Validation(Required=false)]
            public string PaStatus { get; set; }

            /// <summary>
            /// <para>The ID of the SASE user associated with the heartbeat for the minute.</para>
            /// 
            /// <b>Example:</b>
            /// <para>su_e8f218fb171edd167c2ad917d21f53148bdefc510ca1f3c3cc0249d3643d****</para>
            /// </summary>
            [NameInMap("SaseUserId")]
            [Validation(Required=false)]
            public string SaseUserId { get; set; }

            /// <summary>
            /// <para>The CPU utilization, represented as a decimal from 0 to 1, with up to four decimal places. For example, 0.1429 indicates 14.29%. No value is available if no valid proportion is collected.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.1429</para>
            /// </summary>
            [NameInMap("UsedCpu")]
            [Validation(Required=false)]
            public double? UsedCpu { get; set; }

            /// <summary>
            /// <para>The memory utilization, represented as a decimal from 0 to 1, with up to four decimal places. For example, 0.5313 indicates 53.13%. No value is available if no valid proportion is collected.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.5313</para>
            /// </summary>
            [NameInMap("UsedMemory")]
            [Validation(Required=false)]
            public double? UsedMemory { get; set; }

            /// <summary>
            /// <para>The username associated with the heartbeat for the minute.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Mr. Wang</para>
            /// </summary>
            [NameInMap("Username")]
            [Validation(Required=false)]
            public string Username { get; set; }

        }

        /// <summary>
        /// <para>The distribution of online periods.</para>
        /// </summary>
        [NameInMap("DeviceOnlineHeatmap")]
        [Validation(Required=false)]
        public List<List<long?>> DeviceOnlineHeatmap { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D6707286-A50E-57B1-B2CF-EFAC59E850D8</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
