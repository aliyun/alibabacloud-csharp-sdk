// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class AddClientUserDefineRuleRequest : TeaModel {
        /// <summary>
        /// <para>The action type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Add to whitelist</description></item>
        /// <item><description><b>1</b>: Add to blacklist</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ActionType")]
        [Validation(Required=false)]
        public int? ActionType { get; set; }

        /// <summary>
        /// <para>The command line.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/usr/sbin/s****</para>
        /// </summary>
        [NameInMap("Cmdline")]
        [Validation(Required=false)]
        public string Cmdline { get; set; }

        /// <summary>
        /// <para>The traffic direction for standard IP rules (Type 9). A value of in indicates inbound traffic, and a value of out indicates outbound traffic.</para>
        /// 
        /// <b>Example:</b>
        /// <para>out</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The file path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/etc/pam****</para>
        /// </summary>
        [NameInMap("FilePath")]
        [Validation(Required=false)]
        public string FilePath { get; set; }

        /// <summary>
        /// <para>The IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10.240.XX.XX</para>
        /// </summary>
        [NameInMap("IP")]
        [Validation(Required=false)]
        public string IP { get; set; }

        /// <summary>
        /// <para>The list of process hashes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0c9045b5bec90f9825f1f3f64dd4****</para>
        /// </summary>
        [NameInMap("Md5List")]
        [Validation(Required=false)]
        public string Md5List { get; set; }

        /// <summary>
        /// <para>The name of the custom rule.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Rule 1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The new file path for file renaming.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/etc/pam****</para>
        /// </summary>
        [NameInMap("NewFilePath")]
        [Validation(Required=false)]
        public string NewFilePath { get; set; }

        /// <summary>
        /// <para>The parent command line.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/usr/sbin/s****</para>
        /// </summary>
        [NameInMap("ParentCmdline")]
        [Validation(Required=false)]
        public string ParentCmdline { get; set; }

        /// <summary>
        /// <para>The parent process path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c:/windows/system32/i****</para>
        /// </summary>
        [NameInMap("ParentProcPath")]
        [Validation(Required=false)]
        public string ParentProcPath { get; set; }

        /// <summary>
        /// <para>The operating system to which the rule applies. Specify the platform based on the rule type (Type). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>linux</b>: Linux operating system. Supported rule types are 2, 3, 4, 6, 7, 8, and 9.</description></item>
        /// <item><description><b>windows</b>: Windows operating system. Supported rule types are 2, 3, 4, 5, 6, 7, 8, and 9.</description></item>
        /// <item><description><b>all</b>: All operating systems. Supported rule types are 1 and 10.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>linux</para>
        /// </summary>
        [NameInMap("Platform")]
        [Validation(Required=false)]
        public string Platform { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para><b>[Deprecated]</b> The port number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22</para>
        /// </summary>
        [NameInMap("Port")]
        [Validation(Required=false)]
        [Obsolete]
        public int? Port { get; set; }

        /// <summary>
        /// <para>The port number. Valid values: <b>1</b> to <b>65535</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("PortStr")]
        [Validation(Required=false)]
        public string PortStr { get; set; }

        /// <summary>
        /// <para>The process path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c:/windows/system32/i****</para>
        /// </summary>
        [NameInMap("ProcPath")]
        [Validation(Required=false)]
        public string ProcPath { get; set; }

        /// <summary>
        /// <para>The registry value.</para>
        /// 
        /// <b>Example:</b>
        /// <para><em>SECOH-QAD.exe</em></para>
        /// </summary>
        [NameInMap("RegistryContent")]
        [Validation(Required=false)]
        public string RegistryContent { get; set; }

        /// <summary>
        /// <para>The registry key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HKEY_DYN_****</para>
        /// </summary>
        [NameInMap("RegistryKey")]
        [Validation(Required=false)]
        public string RegistryKey { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder, which is an Alibaba Cloud account.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>Specifies whether machines are automatically added to the rule. Default value: add. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>add</b>: Added by default.</description></item>
        /// <item><description><b>del</b>: Not added by default.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>add</para>
        /// </summary>
        [NameInMap("TargetDefault")]
        [Validation(Required=false)]
        public string TargetDefault { get; set; }

        /// <summary>
        /// <para>The rule type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Process hash.</description></item>
        /// <item><description><b>2</b>: Command line.</description></item>
        /// <item><description><b>3</b>: Process network.</description></item>
        /// <item><description><b>4</b>: File read and write.</description></item>
        /// <item><description><b>5</b>: Registry operation.</description></item>
        /// <item><description><b>6</b>: Dynamic-link library loading.</description></item>
        /// <item><description><b>7</b>: File renaming.</description></item>
        /// <item><description><b>8</b>: Network domain name.</description></item>
        /// <item><description><b>9</b>: Network IP address.</description></item>
        /// <item><description><b>10</b>: File path.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public int? Type { get; set; }

    }

}
