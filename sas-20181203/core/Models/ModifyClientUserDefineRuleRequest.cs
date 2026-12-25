// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyClientUserDefineRuleRequest : TeaModel {
        /// <summary>
        /// <para>The operation type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Adds to the whitelist.</description></item>
        /// <item><description><b>1</b>: Adds to the blacklist.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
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
        /// <para>The traffic direction for common IP rules (Type 9). A value of in indicates inbound traffic, and a value of out indicates outbound traffic.</para>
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
        /// <para>/etc/pam.d/su****</para>
        /// </summary>
        [NameInMap("FilePath")]
        [Validation(Required=false)]
        public string FilePath { get; set; }

        /// <summary>
        /// <para>The IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.1.XX.XX</para>
        /// </summary>
        [NameInMap("IP")]
        [Validation(Required=false)]
        public string IP { get; set; }

        /// <summary>
        /// <para>The ID of the custom rule.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListClientUserDefineRules~~">ListClientUserDefineRules</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>210****</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The list of process hashes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aa5ee3ed4363c9d195a591a70281****,3e522d6f3bf5cf88bb77e9ff3d13****</para>
        /// </summary>
        [NameInMap("Md5List")]
        [Validation(Required=false)]
        public string Md5List { get; set; }

        /// <summary>
        /// <para>The rule name.</para>
        /// <remarks>
        /// <para>Note: If the name length exceeds the limit, the operation returns UserDefineRuleNameTooLong (HTTP 400) and the error message The user-defined rule name is too long.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Rule****</para>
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
        /// <para>C:/Windows/System32/cmd****</para>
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
        /// <para>The port number. <b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>22</para>
        /// </summary>
        [NameInMap("Port")]
        [Validation(Required=false)]
        [Obsolete]
        public int? Port { get; set; }

        /// <summary>
        /// <para>The port number. Valid values: 1 to 65535.</para>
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
        /// <para>/root/1111/****</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("ProcPath")]
        [Validation(Required=false)]
        public string ProcPath { get; set; }

        /// <summary>
        /// <para>The registry value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SECOH-QAD****</para>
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
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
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
        /// <para>The rule type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: process hash</description></item>
        /// <item><description><b>2</b>: command line</description></item>
        /// <item><description><b>3</b>: process network</description></item>
        /// <item><description><b>4</b>: file read and write</description></item>
        /// <item><description><b>5</b>: registry operation</description></item>
        /// <item><description><b>6</b>: dynamic-link library loading</description></item>
        /// <item><description><b>7</b>: file renaming</description></item>
        /// </list>
        /// <para>This parameter is required. If this parameter is not provided, the service returns InvalidUserDefineRuleType (HTTP 400) and the error message Invalid Type value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public int? Type { get; set; }

    }

}
