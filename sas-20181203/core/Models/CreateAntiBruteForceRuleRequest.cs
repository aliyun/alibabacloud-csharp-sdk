// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateAntiBruteForceRuleRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether the protection rule against brute-force attacks is configured in the Settings as the default rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If an asset is not covered by other rules, the default rule is applied.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DefaultRule")]
        [Validation(Required=false)]
        public bool? DefaultRule { get; set; }

        /// <summary>
        /// <para>Specifies the threshold for the number of account logon failures. Unit: attempts. Valid values: 2, 3, 4, 5, 10, 50, 80, and 100.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("FailCount")]
        [Validation(Required=false)]
        public int? FailCount { get; set; }

        /// <summary>
        /// <para>Specifies the duration for which an account is blocked from logging on, in minutes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>5</b>: 5 minutes</description></item>
        /// <item><description><b>15</b>: 15 minutes</description></item>
        /// <item><description><b>30</b>: 30 minutes</description></item>
        /// <item><description><b>60</b>: 1 hour</description></item>
        /// <item><description><b>120</b>: 2 hours</description></item>
        /// <item><description><b>360</b>: 6 hours</description></item>
        /// <item><description><b>720</b>: 12 hours</description></item>
        /// <item><description><b>1440</b>: 24 hours</description></item>
        /// <item><description><b>10080</b>: 7 days</description></item>
        /// <item><description><b>52560000</b>: Permanent (100 years)</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("ForbiddenTime")]
        [Validation(Required=false)]
        public int? ForbiddenTime { get; set; }

        /// <summary>
        /// <para>The name of the protection rule against brute-force attacks.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TestAntiBruteForceRule</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The protocol types supported for interception by the protection rule against brute-force attacks.</para>
        /// </summary>
        [NameInMap("ProtocolType")]
        [Validation(Required=false)]
        public CreateAntiBruteForceRuleRequestProtocolType ProtocolType { get; set; }
        public class CreateAntiBruteForceRuleRequestProtocolType : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable RDP interception. Enabled by default. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>on</b>: Enabled.</description></item>
            /// <item><description><b>off</b>: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>on</para>
            /// </summary>
            [NameInMap("Rdp")]
            [Validation(Required=false)]
            public string Rdp { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable SQL Server interception. Disabled by default. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>on</b>: Enabled.</description></item>
            /// <item><description><b>off</b>: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>off</para>
            /// </summary>
            [NameInMap("SqlServer")]
            [Validation(Required=false)]
            public string SqlServer { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable SSH interception. Enabled by default. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>on</b>: Enabled.</description></item>
            /// <item><description><b>off</b>: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>on</para>
            /// </summary>
            [NameInMap("Ssh")]
            [Validation(Required=false)]
            public string Ssh { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The source IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.XX.XX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

        /// <summary>
        /// <para>The Settings for the time threshold when account logon failed, in minutes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: 1 minute</description></item>
        /// <item><description><b>2</b>: 2 minutes</description></item>
        /// <item><description><b>5</b>: 5 minutes</description></item>
        /// <item><description><b>10</b>: 10 minutes</description></item>
        /// <item><description><b>15</b>: 15 minutes</description></item>
        /// </list>
        /// <remarks>
        /// <para>The Span, FailCount, and ForbiddenTime parameters form an array that combines into a protection rule against brute-force attacks. This rule specifies that if an account exceeds the allowed number of times when account logon failed within a specified time span, the account is blocked from logging on for a specified duration.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Span")]
        [Validation(Required=false)]
        public int? Span { get; set; }

        /// <summary>
        /// <para>The list of UUIDs of the servers to which the protection rule against brute-force attacks applies.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("UuidList")]
        [Validation(Required=false)]
        public List<string> UuidList { get; set; }

    }

}
