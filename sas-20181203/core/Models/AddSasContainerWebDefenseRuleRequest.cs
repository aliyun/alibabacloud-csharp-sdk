// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class AddSasContainerWebDefenseRuleRequest : TeaModel {
        /// <summary>
        /// <para>The list of defense paths for the rule.</para>
        /// </summary>
        [NameInMap("PathConfDTOList")]
        [Validation(Required=false)]
        public List<AddSasContainerWebDefenseRuleRequestPathConfDTOList> PathConfDTOList { get; set; }
        public class AddSasContainerWebDefenseRuleRequestPathConfDTOList : TeaModel {
            /// <summary>
            /// <para>The backup path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/tmp/test</para>
            /// </summary>
            [NameInMap("BackupPath")]
            [Validation(Required=false)]
            public string BackupPath { get; set; }

            /// <summary>
            /// <para>The action to perform. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>block</b>: Block.</description></item>
            /// <item><description><b>audit</b>: Alert.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>audit</para>
            /// </summary>
            [NameInMap("DefenseMode")]
            [Validation(Required=false)]
            public string DefenseMode { get; set; }

            /// <summary>
            /// <para>The defense path.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/test/</para>
            /// </summary>
            [NameInMap("DefensePath")]
            [Validation(Required=false)]
            public string DefensePath { get; set; }

            /// <summary>
            /// <para>The excluded file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/test/aa</para>
            /// </summary>
            [NameInMap("ExcludeFile")]
            [Validation(Required=false)]
            public string ExcludeFile { get; set; }

            /// <summary>
            /// <para>The excluded file path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/test/tt</para>
            /// </summary>
            [NameInMap("ExcludeFilePath")]
            [Validation(Required=false)]
            public string ExcludeFilePath { get; set; }

            /// <summary>
            /// <para>The excluded file type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>jsp</para>
            /// </summary>
            [NameInMap("ExcludeFileType")]
            [Validation(Required=false)]
            public string ExcludeFileType { get; set; }

            /// <summary>
            /// <para>The Defense mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Basic pattern (whitelist).</description></item>
            /// <item><description><b>1</b>: Complex pattern (blacklist).</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("GuardType")]
            [Validation(Required=false)]
            public int? GuardType { get; set; }

            /// <summary>
            /// <para>The included file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/test/t1</para>
            /// </summary>
            [NameInMap("IncludeFile")]
            [Validation(Required=false)]
            public string IncludeFile { get; set; }

            /// <summary>
            /// <para>The included file type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>*.jsp</para>
            /// </summary>
            [NameInMap("IncludeFileType")]
            [Validation(Required=false)]
            public string IncludeFileType { get; set; }

            /// <summary>
            /// <para>The list of whitelisted processes.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("ProcessPathList")]
            [Validation(Required=false)]
            public List<string> ProcessPathList { get; set; }

        }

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
        /// <para>The name of the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-2020</para>
        /// </summary>
        [NameInMap("RuleName")]
        [Validation(Required=false)]
        public string RuleName { get; set; }

    }

}
