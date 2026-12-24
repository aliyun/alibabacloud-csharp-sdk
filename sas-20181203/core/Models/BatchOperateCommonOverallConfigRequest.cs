// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class BatchOperateCommonOverallConfigRequest : TeaModel {
        /// <summary>
        /// <para>The switch status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>on</b>: Enabled.</description></item>
        /// <item><description><b>off</b>: Disabled.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>on</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The configuration type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>kdump_switch</b>: Proactive defense optimization.</description></item>
        /// <item><description><b>threat_detect</b>: Adaptive threat detection.</description></item>
        /// <item><description><b>suspicious_aggregation</b>: Associate alerting.</description></item>
        /// <item><description><b>alidetect</b>: File detection.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_38857</b>: High-risk operations performed by Linux entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50858</b>: High-risk operations performed by Linux web services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50859</b>: Suspicious operations performed by Linux entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50862</b>: Advanced protection for Cloud Assistant on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50867</b>: Malicious file implantation on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50868</b>: Suspicious file implantation on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_64025</b>: Command execution by Linux entry services [Enhanced pattern].</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51229</b>: High-risk operations performed by Windows browser services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51230</b>: Suspicious operations performed by Windows entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51232</b>: High-risk operations performed by Windows system processes.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51233</b>: High-risk operations performed by Windows Java services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51234</b>: High-risk operations performed by Windows Office components.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51235</b>: High-risk operations performed by Windows web services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52820</b>: Malicious file implantation on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52826</b>: High-risk operations performed by Windows entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_55251</b>: High-risk operations performed by Windows database services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_63725</b>: Suspicious script or binary file implantation by Windows entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_3277</b>: Suspicious process startup on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50983</b>: Command obfuscation on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51200</b>: Downloading and running malicious files via the Linux command line.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_71131</b>: Suspicious behavior sequences performed by Linux entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51225</b>: High-risk commands executed by Windows PowerShell.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51226</b>: Suspicious commands executed by Windows PowerShell.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52821</b>: Suspicious process startup on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57242</b>: Malicious command execution on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57340</b>: Downloading and running malicious files via the Windows command line.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_39659</b>: Protection of sensitive registry keys on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52816</b>: High-risk account manipulation on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54365</b>: Creation of service auto-start items on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54366</b>: Creation of high-risk auto-start items on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54367</b>: Creation of scheduled node auto-start items on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54368</b>: Creation of registry auto-start items on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54369</b>: Creation of WMI auto-start items on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50869</b>: Unauthorized execution of high-risk commands on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_53272</b>: Privilege escalation by exploiting kernel vulnerabilities on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54395</b>: Unauthorized reading and writing of sensitive files on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57897</b>: Suspected privilege escalation on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52825</b>: Unauthorized execution of high-risk commands on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_5507</b>: Malicious drivers on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50876</b>: Bypassing security software on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_53168</b>: Process debugging on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54699</b>: Dynamic-link library hijacking on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_62981</b>: Bypassing security monitoring on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52815</b>: Loading of high-risk drivers on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52823</b>: Running of high-risk ARK tools on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54373</b>: Bypassing security software on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54374</b>: Clearing of intrusion traces on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54265</b>: PAM module hijacking on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54953</b>: HashDump attacks on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54383</b>: Credential theft by Mimikatz on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54384</b>: HashDump attacks on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50861</b>: Information probing on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52818</b>: Information probing on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54034</b>: Internal network scanning on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51228</b>: High-risk lateral movement tools on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50870</b>: Reverse shells on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50873</b>: Command execution by web shells.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51236</b>: Reverse shells on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50877</b>: Malicious program communication on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50884</b>: Suspicious worm script behavior on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50885</b>: Malicious script behavior on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51201</b>: Ransomware virus on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51202</b>: Suspicious ransomware behavior on Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52827</b>: Ransomware virus on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52828</b>: Suspicious ransomware behavior on Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52829</b>: Delete system backups on Windows.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("TypeList")]
        [Validation(Required=false)]
        public List<string> TypeList { get; set; }

    }

}
