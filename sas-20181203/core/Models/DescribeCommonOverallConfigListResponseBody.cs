// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeCommonOverallConfigListResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of configuration information for the main switches.</para>
        /// </summary>
        [NameInMap("OverallList")]
        [Validation(Required=false)]
        public List<DescribeCommonOverallConfigListResponseBodyOverallList> OverallList { get; set; }
        public class DescribeCommonOverallConfigListResponseBodyOverallList : TeaModel {
            /// <summary>
            /// <para>The list of asset authorization versions.</para>
            /// </summary>
            [NameInMap("AuthVersionList")]
            [Validation(Required=false)]
            public List<string> AuthVersionList { get; set; }

            /// <summary>
            /// <para>The switch status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>off</b>: Disabled.</description></item>
            /// <item><description><b>on</b>: Enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>on</para>
            /// </summary>
            [NameInMap("Config")]
            [Validation(Required=false)]
            public string Config { get; set; }

            /// <summary>
            /// <para>The total number of main switch configurations queried.</para>
            /// 
            /// <b>Example:</b>
            /// <para>184</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

            /// <summary>
            /// <para>The configuration type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>kdump_switch</b>: Proactive defense optimization.</description></item>
            /// <item><description><b>threat_detect</b>: Adaptive threat detection.</description></item>
            /// <item><description><b>suspicious_aggregation</b>: Alerting associate.</description></item>
            /// <item><description><b>alidetect</b>: File detection.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_38857</b>: High-risk operations executed by Linux entry services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50858</b>: High-risk operations executed by Linux web services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50859</b>: Suspicious operations executed by Linux entry services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50862</b>: Advanced protection for Linux Cloud Assistant.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50867</b>: Malicious file implantation in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50868</b>: Suspicious file implantation in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_64025</b>: Command execution by Linux entry services [Enhanced pattern].</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51229</b>: High-risk operations executed by Windows browser services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51230</b>: Suspicious operations executed by Windows entry services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51232</b>: High-risk operations executed by Windows system processes.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51233</b>: High-risk operations executed by Windows Java services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51234</b>: High-risk operations executed by Windows Office components.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51235</b>: High-risk operations executed by Windows web services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52820</b>: Malicious file implantation in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52826</b>: High-risk operations executed by Windows entry services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_55251</b>: High-risk operations executed by Windows database services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_63725</b>: Suspicious script or binary file implantation by Windows entry services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_3277</b>: Suspicious process startup in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50983</b>: Command obfuscation in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51200</b>: Malicious file download and execution via Linux command line.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_71131</b>: Suspicious behavior sequences executed by Linux entry services.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51225</b>: High-risk commands executed by Windows PowerShell.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51226</b>: Suspicious commands executed by Windows PowerShell.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52821</b>: Suspicious process startup in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57242</b>: Malicious command execution in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57340</b>: Malicious file download and execution via Windows command line.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_39659</b>: Protection of sensitive registry keys in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52816</b>: High-risk account manipulation in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54365</b>: Service auto-start item creation in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54366</b>: High-risk auto-start item creation in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54367</b>: Scheduled node auto-start item creation in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54368</b>: Registry auto-start item creation in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54369</b>: WMI auto-start item creation in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50869</b>: Unauthorized execution of high-risk commands in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_53272</b>: Privilege escalation by exploiting kernel vulnerabilities in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54395</b>: Unauthorized reading and writing of sensitive files in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57897</b>: Suspected privilege escalation in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52825</b>: Unauthorized execution of high-risk commands in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_5507</b>: Malicious drivers in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50876</b>: Security software evasion in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_53168</b>: Process debugging in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54699</b>: Dynamic-link library hijacking in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_62981</b>: Security monitoring bypass in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52815</b>: High-risk driver loading in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52823</b>: High-risk ARK tool execution in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54373</b>: Security software evasion in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54374</b>: Intrusion trace clearing in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54265</b>: PAM module hijacking in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54953</b>: HashDump attacks in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54383</b>: MimiKatz credential theft in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54384</b>: HashDump attacks in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50861</b>: Information probing in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52818</b>: Information probing in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54034</b>: Internal network scanning in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51228</b>: High-risk lateral movement tools in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50870</b>: Reverse shells in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50873</b>: Command execution by webshells.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51236</b>: Reverse shells in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50877</b>: Malicious program communication in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50884</b>: Suspicious worm script behavior in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50885</b>: Malicious script behavior in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51201</b>: Ransomware virus in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51202</b>: Suspicious ransomware behavior in Linux.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52827</b>: Ransomware virus in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52828</b>: Suspicious ransomware behavior in Windows.</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52829</b>: System backup delete behavior in Windows.</description></item>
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
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CE500770-42D3-442E-9DDD-156E0F9F3B45</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
