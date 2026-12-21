// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetFileDetectReportResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code. A value of <b>200</b> indicates success. Other values indicate failure. You can use this field to determine the cause of the failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetFileDetectReportResponseBodyData Data { get; set; }
        public class GetFileDetectReportResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The basic information of the detected file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///         &quot;sha256&quot;: &quot;&quot;,
            ///         &quot;sha512&quot;: &quot;&quot;,
            ///         &quot;source&quot;: &quot;aegis&quot;,
            ///         &quot;gmt_first_submit&quot;: &quot;&quot;,
            ///         &quot;sha1&quot;: &quot;&quot;,
            ///         &quot;virus_result&quot;: &quot;&quot;,
            ///         &quot;webshell_result&quot;: &quot;&quot;,
            ///         &quot;gmt_update&quot;: &quot;&quot;,
            ///         &quot;sandbox_result&quot;: &quot;2&quot;,
            ///         &quot;fileSize&quot;: &quot;363752&quot;,
            ///         &quot;virus_name&quot;: &quot;&quot;,
            ///     }</para>
            /// </summary>
            [NameInMap("Basic")]
            [Validation(Required=false)]
            public string Basic { get; set; }

            /// <summary>
            /// <para>The hash value of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c42b5f6bde0b730ece2923266333****</para>
            /// </summary>
            [NameInMap("FileHash")]
            [Validation(Required=false)]
            public string FileHash { get; set; }

            /// <summary>
            /// <para>The name of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Mining programs</para>
            /// </summary>
            [NameInMap("Filename")]
            [Validation(Required=false)]
            public string Filename { get; set; }

            /// <summary>
            /// <para>Indicates whether the file data exists in the cloud sandbox. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: The file data exists.</description></item>
            /// <item><description><b>false</b>: The file data does not exist.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("HasData")]
            [Validation(Required=false)]
            public bool? HasData { get; set; }

            /// <summary>
            /// <para>The threat intelligence events, represented as a JSON array.</para>
            /// <para>Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Threat categories. The value is an array. Elements in the array include DDoS Trojan, mining programs, network-layer intrusion, network service scanning, network share discovery, miner pool, vulnerability exploits, dark web, malicious logon, malicious download source, central control IP, Web Shell, and web attacks.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;Mining programs&quot;]</para>
            /// </summary>
            [NameInMap("Intelligences")]
            [Validation(Required=false)]
            public string Intelligences { get; set; }

            /// <summary>
            /// <para>The detailed detection report of the cloud sandbox.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;BehaviorData&quot;: {}, &quot;ProcessData&quot;: {}, &quot;SandboxData&quot;: {}, &quot;AttackData&quot;: [], &quot;NetworkData&quot;: {}, &quot;SolutionData&quot;: {}, &quot;FileData&quot;: {}}</para>
            /// </summary>
            [NameInMap("Sandbox")]
            [Validation(Required=false)]
            public string Sandbox { get; set; }

            /// <summary>
            /// <para>Indicates whether to display the detection report. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: yes</description></item>
            /// <item><description><b>false</b>: no</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ShowTab")]
            [Validation(Required=false)]
            public bool? ShowTab { get; set; }

            /// <summary>
            /// <para>The threat level. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: normal</description></item>
            /// <item><description><b>1</b>: suspicious </description></item>
            /// <item><description><b>2</b>: high-risk</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ThreatLevel")]
            [Validation(Required=false)]
            public long? ThreatLevel { get; set; }

            /// <summary>
            /// <para>The risk tags and server tags analyzed from threat intelligence and security events. The value is a string array. Each element in the array contains the following fields:</para>
            /// <list type="bullet">
            /// <item><description><b>threat_type_desc</b>: the threat type.</description></item>
            /// <item><description><b>last_find_time</b>: the time when the threat was last detected.</description></item>
            /// <item><description><b>risk_type</b>: indicates whether the tag is malicious. A value of 0 indicates a non-malicious tag, 1 indicates a malicious tag, and -1 indicates an unknown tag.</description></item>
            /// <item><description><b>threat_type</b>: the threat type. The value is an array. Elements in the array include network-layer intrusion, network service scanning, network share discovery, miner pool, vulnerability exploits, dark web, malicious logon, malicious download source, central control IP, Web Shell, and web attacks.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;threat_type_desc&quot;: &quot;Mining programs&quot;,&quot;risk_type&quot;: 1,&quot;threat_type&quot;: &quot;&quot;}]</para>
            /// </summary>
            [NameInMap("ThreatTypes")]
            [Validation(Required=false)]
            public string ThreatTypes { get; set; }

        }

        /// <summary>
        /// <para>The additional message returned for the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier generated by Alibaba Cloud for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A4EB8B1C-1DEC-5E18-BCD0-D1BBB393XXXX</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The call is successful.</description></item>
        /// <item><description><b>false</b>: The call fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
