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
            /// <item><description><b>off</b>: Off.</description></item>
            /// <item><description><b>on</b>: On.</description></item>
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
            /// <item><description><b>kdump_switch</b>: Proactive defense optimization experience</description></item>
            /// <item><description><b>threat_detect</b>: Adaptive threat detection capability</description></item>
            /// <item><description><b>suspicious_aggregation</b>: Associate alerting</description></item>
            /// <item><description><b>alidetect</b>: File detection</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_38857</b>: High-risk operations executed by Linux entry services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50858</b>: High-risk operations executed by Linux web services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50859</b>: Suspicious operations executed by Linux entry services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50862</b>: Cloud Assistant advanced protection on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50867</b>: Malicious file injection on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50868</b>: Suspicious file injection on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_64025</b>: Command execution by Linux entry services [Enhanced pattern]</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51229</b>: High-risk operations executed by Windows browser services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51230</b>: Suspicious operations executed by Windows entry services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51232</b>: High-risk operations executed by Windows system processes</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51233</b>: High-risk operations executed by Windows Java services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51234</b>: High-risk operations executed by Windows Office components</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51235</b>: High-risk operations executed by Windows web services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52820</b>: Malicious file injection on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52826</b>: High-risk operations executed by Windows entry services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_55251</b>: High-risk operations executed by Windows database services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_63725</b>: Suspicious script or binary file injection by Windows entry services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_3277</b>: Suspicious process startup on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50983</b>: Command obfuscation on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51200</b>: Downloading and running malicious files via Linux command line</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_71131</b>: Suspicious behavior sequences executed by Linux entry services</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51225</b>: High-risk commands executed by Windows PowerShell</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51226</b>: Suspicious commands executed by Windows PowerShell</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52821</b>: Suspicious process startup on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57242</b>: Malicious command execution on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57340</b>: Downloading and running malicious files via Windows command line</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_39659</b>: Protection for sensitive Windows registry keys</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52816</b>: High-risk account manipulation on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54365</b>: Creation of service auto-start items on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54366</b>: Creation of high-risk auto-start items on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54367</b>: Creation of scheduled node auto-start items on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54368</b>: Creation of registry auto-start items on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54369</b>: Creation of WMI auto-start items on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50869</b>: Unauthorized execution of high-risk commands on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_53272</b>: Privilege escalation by exploiting kernel vulnerabilities on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54395</b>: Unauthorized reading and writing of sensitive files on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57897</b>: Suspected privilege escalation on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52825</b>: Unauthorized execution of high-risk commands on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_5507</b>: Malicious drivers on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50876</b>: Evasion of security software on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_53168</b>: Process debugging on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54699</b>: Dynamic-link library hijacking on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_62981</b>: Bypassing security monitoring on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52815</b>: Loading of high-risk drivers on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52823</b>: Running of high-risk ARK tools on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54373</b>: Evasion of security software on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54374</b>: Intrusion trace clearing on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54265</b>: PAM module hijacking on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54953</b>: HashDump attacks on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54383</b>: Credential theft by Mimikatz on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54384</b>: HashDump attacks on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50861</b>: Information probing on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52818</b>: Information probing on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54034</b>: Internal network scanning on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51228</b>: High-risk lateral movement tools on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50870</b>: Reverse shells on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50873</b>: Command execution by web shells</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51236</b>: Reverse shells on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50877</b>: Malicious program communication on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50884</b>: Suspicious worm script behavior on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50885</b>: Malicious script behavior on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51201</b>: Ransomware virus on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51202</b>: Suspicious ransomware behavior on Linux</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52827</b>: Ransomware virus on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52828</b>: Suspicious ransomware behavior on Windows</description></item>
            /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52829</b>: Delete system backup behavior on Windows</description></item>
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
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CE500770-42D3-442E-9DDD-156E0F9F3B45</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
