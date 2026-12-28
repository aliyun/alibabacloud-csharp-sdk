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
        /// <para>The ID of the member accounts in the resource folder, which is an Alibaba Cloud account.</para>
        /// <remarks>
        /// <para>Invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The configuration type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>kdump_switch</b>: Proactive defense optimization experience.</description></item>
        /// <item><description><b>threat_detect</b>: Adaptive threat detection capability.</description></item>
        /// <item><description><b>suspicious_aggregation</b>: associate alerting.</description></item>
        /// <item><description><b>alidetect</b>: File detection.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_38857</b>: High-risk operations executed by Linux entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50858</b>: High-risk operations executed by Linux web services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50859</b>: Suspicious operations executed by Linux entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50862</b>: Advanced protection for Linux Cloud Assistant.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50867</b>: Malicious files implanted in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50868</b>: Suspicious files implanted in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_64025</b>: Commands executed by Linux entry services [Enhanced pattern].</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51229</b>: High-risk operations executed by Windows browser services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51230</b>: Suspicious operations executed by Windows entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51232</b>: High-risk operations executed by Windows system processes.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51233</b>: High-risk operations executed by Windows Java services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51234</b>: High-risk operations executed by Windows Office components.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51235</b>: High-risk operations executed by Windows web services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52820</b>: Malicious files implanted in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52826</b>: High-risk operations executed by Windows entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_55251</b>: High-risk operations executed by Windows database services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_63725</b>: Suspicious scripts or binary files implanted by Windows entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_3277</b>: Startup of suspicious Linux processes.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50983</b>: Linux command obfuscation.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51200</b>: Malicious files downloaded and executed via Linux command line.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_71131</b>: Suspicious behavior sequences executed by Linux entry services.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51225</b>: High-risk commands executed by Windows PowerShell.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51226</b>: Suspicious commands executed by Windows PowerShell.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52821</b>: Startup of suspicious Windows processes.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57242</b>: Execution of malicious commands in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57340</b>: Malicious files downloaded and executed via Windows command line.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_39659</b>: Protection of sensitive Windows registry keys.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52816</b>: High-risk account manipulation behaviors in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54365</b>: Creation of service auto-start items in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54366</b>: Creation of high-risk auto-start items in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54367</b>: Creation of scheduled node auto-start items in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54368</b>: Creation of registry auto-start items in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54369</b>: Creation of WMI auto-start items in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50869</b>: Unauthorized execution of high-risk commands in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_53272</b>: Privilege escalation by exploiting kernel vulnerabilities in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54395</b>: Unauthorized reading and writing of sensitive files in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_57897</b>: Suspected privilege escalation behaviors in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52825</b>: Unauthorized execution of high-risk commands in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_5507</b>: Malicious drivers in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50876</b>: Evasion of security software in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_53168</b>: Process debugging in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54699</b>: Dynamic-link library hijacking in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_62981</b>: Bypassing of security monitoring in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52815</b>: Loading of high-risk drivers in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52823</b>: Execution of high-risk ARK tools in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54373</b>: Evasion of security software in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54374</b>: Clearing of intrusion traces in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54265</b>: PAM module hijacking in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54953</b>: HashDump attacks in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54383</b>: Credential theft by Mimikatz in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54384</b>: HashDump attacks in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50861</b>: Information probing in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52818</b>: Information probing in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_54034</b>: Internal network scanning in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51228</b>: High-risk lateral movement tools in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50870</b>: Reverse shells in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50873</b>: Command execution by web shells.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51236</b>: Reverse shells in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50877</b>: Malicious program communication in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50884</b>: Suspicious worm script behaviors in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_50885</b>: Malicious script behaviors in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51201</b>: Ransom virus in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_51202</b>: Suspicious ransomware behaviors in Linux.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52827</b>: Ransom virus in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52828</b>: Suspicious ransomware behaviors in Windows.</description></item>
        /// <item><description><b>USER-ENABLE-SWITCH-TYPE_52829</b>: Windows delete system backup behavior.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("TypeList")]
        [Validation(Required=false)]
        public List<string> TypeList { get; set; }

    }

}
