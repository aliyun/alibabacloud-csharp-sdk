// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeCommonOverallConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The configuration information.</para>
        /// </summary>
        [NameInMap("OverallConfig")]
        [Validation(Required=false)]
        public DescribeCommonOverallConfigResponseBodyOverallConfig OverallConfig { get; set; }
        public class DescribeCommonOverallConfigResponseBodyOverallConfig : TeaModel {
            /// <summary>
            /// <para>The switch status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>on</b>: Enabled.</description></item>
            /// <item><description><b>off</b>: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>on</para>
            /// </summary>
            [NameInMap("Config")]
            [Validation(Required=false)]
            public string Config { get; set; }

            /// <summary>
            /// <para>The configuration type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>kdump_switch</b>: Proactive defense experience optimization</description></item>
            /// <item><description><b>threat_detect</b>: Adaptive threat detection</description></item>
            /// <item><description><b>suspicious_aggregation</b>: Alerting associate</description></item>
            /// <item><description><b>alidetect</b>: File detection</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_3277</b>: Suspicious process startup</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_5507</b>: Malicious driver</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_38857</b>: High-risk operations executed by entry services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50858</b>: High-risk operations executed by web services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50859</b>: Suspicious operations executed by entry services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50861</b>: Information probing</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50862</b>: Cloud Assistant advanced protection</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50867</b>: Malicious file implantation</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50868</b>: Suspicious file implantation</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50869</b>: Unauthorized execution of high-risk commands</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50870</b>: Reverse shell</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50873</b>: WebShell command execution</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50876</b>: Evasion of security software</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50877</b>: Malicious program communication</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50884</b>: Suspicious worm script behavior</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50885</b>: Malicious script behavior</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50983</b>: Obfuscation command</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51200</b>: Command line download and execution of malicious files</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51201</b>: Ransomware virus</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51202</b>: Suspicious ransomware behavior</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_53168</b>: Process debugging</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_53272</b>: Privilege escalation by exploiting kernel vulnerabilities</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54034</b>: Internal network scanning</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54265</b>: PAM module hijacking</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54395</b>: Unauthorized read and write of sensitive files</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54699</b>: Dynamic-link library hijacking</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54953</b>: HashDump attack</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57897</b>: Suspected privilege escalation behavior</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_62981</b>: Bypassing security monitoring</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_64025</b>: Command execution by entry services [enhanced pattern]</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_39659</b>: Sensitive registry key protection</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51225</b>: High-risk command execution by PowerShell</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51226</b>: Suspicious command execution by PowerShell</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51228</b>: High-risk lateral movement tool</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51229</b>: High-risk operations executed by browser services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51230</b>: Suspicious operations executed by entry services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51232</b>: High-risk operations executed by system processes</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51233</b>: High-risk operations executed by Java services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51234</b>: High-risk operations executed by Office components</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51235</b>: High-risk operations executed by web services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51236</b>: Reverse shell</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52815</b>: High-risk driver loading</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52816</b>: High-risk account manipulation behavior</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52818</b>: Information probing</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52820</b>: Malicious file implantation</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52821</b>: Suspicious process startup</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52823</b>: Execution of high-risk ARK tools</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52825</b>: Unauthorized execution of high-risk commands</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52826</b>: High-risk operations executed by entry services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52827</b>: Ransomware virus</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52828</b>: Suspicious ransomware behavior</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52829</b>: System backup delete behavior</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54168</b>: LSA security authority service protection</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54365</b>: Creation of service auto-start items</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54366</b>: Creation of high-risk auto-start items</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54367</b>: Creation of scheduled node auto-start items</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54368</b>: Creation of registry auto-start items</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54369</b>: Creation of WMI auto-start items</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54373</b>: Evasion of security software</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54374</b>: Intrusion trace cleanup</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54384</b>: HashDump attack</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_55251</b>: High-risk operations executed by database services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57242</b>: Malicious command execution</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57340</b>: Command line download and execution of malicious files</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_62357</b>: Cloud Assistant service information probing</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_63725</b>: Suspicious script or binary file implantation by entry services</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>kdump_switch</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request, which is a unique identifier generated by Alibaba Cloud for the request. You can use this ID to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6D9CDB47-6191-4415-BE63-7E8B12CD4FBE</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
