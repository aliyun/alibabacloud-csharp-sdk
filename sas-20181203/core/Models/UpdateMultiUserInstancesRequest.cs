// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateMultiUserInstancesRequest : TeaModel {
        /// <summary>
        /// <para>The member instances.</para>
        /// </summary>
        [NameInMap("MemberInstances")]
        [Validation(Required=false)]
        public List<UpdateMultiUserInstancesRequestMemberInstances> MemberInstances { get; set; }
        public class UpdateMultiUserInstancesRequestMemberInstances : TeaModel {
            /// <summary>
            /// <para>The Alibaba Cloud account UID of the member.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1766185894104675</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public long? AliUid { get; set; }

            /// <summary>
            /// <para>The anti-ransomware capacity allocated to the member. Unit: GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("AntiRansomwareCapacity")]
            [Validation(Required=false)]
            public long? AntiRansomwareCapacity { get; set; }

            /// <summary>
            /// <para>The billing method. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>PREPAID</b>: subscription</description></item>
            /// <item><description><b>POSTPAID</b> (default): pay-as-you-go</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PREPAID</para>
            /// </summary>
            [NameInMap("ChargeType")]
            [Validation(Required=false)]
            public string ChargeType { get; set; }

            /// <summary>
            /// <para>The number of cloud platform configuration check scans allocated to the member. Unit: scans per month.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("CspmCapacity")]
            [Validation(Required=false)]
            public long? CspmCapacity { get; set; }

            /// <summary>
            /// <para>The number of cloud platform configuration check instance authorizations allocated to the member accounts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("CspmInstanceCapacity")]
            [Validation(Required=false)]
            public long? CspmInstanceCapacity { get; set; }

            /// <summary>
            /// <para>The number of honeypot authorizations allocated to the member.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("HoneypotCapacity")]
            [Validation(Required=false)]
            public long? HoneypotCapacity { get; set; }

            /// <summary>
            /// <para>The number of image scan authorizations allocated to the member.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ImageScanCapacity")]
            [Validation(Required=false)]
            public long? ImageScanCapacity { get; set; }

            /// <summary>
            /// <para>The instance ID of the Security Center purchased by the member accounts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sas-p0anpb26my69</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The operation type. Valid values:  </para>
            /// <list type="bullet">
            /// <item><description><b>ADD</b>: add </description></item>
            /// <item><description><b>CHANGE</b>: change</description></item>
            /// <item><description><b>DEL</b>: delete</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CHANGE</para>
            /// </summary>
            [NameInMap("OptType")]
            [Validation(Required=false)]
            public string OptType { get; set; }

            /// <summary>
            /// <para>The synthetic order ID pre-registered by the frontend for custom binding during new purchases. This is not a real transaction order ID. If you specify this parameter, the system uses it and skips the default binding. If you do not specify this parameter, the backend generates an ID and performs the default binding.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("OrderId")]
            [Validation(Required=false)]
            public long? OrderId { get; set; }

            /// <summary>
            /// <para>The application protection quota allocated to the member. Unit: quotas per month.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("RaspCapacity")]
            [Validation(Required=false)]
            public long? RaspCapacity { get; set; }

            /// <summary>
            /// <para>The number of malicious file detection SDK authorizations allocated to the member.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("SdkCapacity")]
            [Validation(Required=false)]
            public long? SdkCapacity { get; set; }

            /// <summary>
            /// <para>The log storage capacity allocated to the member. Unit: GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("SlsCapacity")]
            [Validation(Required=false)]
            public long? SlsCapacity { get; set; }

            /// <summary>
            /// <para>The instance status of the member accounts. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: valid</description></item>
            /// <item><description><b>2</b>: invalid</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The threat analysis capacity allocated to the member. Unit: GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("ThreatAnalysisCapacity")]
            [Validation(Required=false)]
            public long? ThreatAnalysisCapacity { get; set; }

            /// <summary>
            /// <para>The log ingestion traffic for Cloud Threat Detection and Response allocated to the member. Unit: GB per day.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ThreatAnalysisFlow")]
            [Validation(Required=false)]
            public long? ThreatAnalysisFlow { get; set; }

            /// <summary>
            /// <para>The Security Center edition to bind. Valid values:  </para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Free Edition </description></item>
            /// <item><description><b>3</b>: Enterprise Edition</description></item>
            /// <item><description><b>5</b>: Premium Edition</description></item>
            /// <item><description><b>6</b>: Anti-virus Edition    </description></item>
            /// <item><description><b>7</b>: Ultimate Edition</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

            /// <summary>
            /// <para>The authorization usage information of the member accounts.</para>
            /// </summary>
            [NameInMap("VersionSummary")]
            [Validation(Required=false)]
            public List<UpdateMultiUserInstancesRequestMemberInstancesVersionSummary> VersionSummary { get; set; }
            public class UpdateMultiUserInstancesRequestMemberInstancesVersionSummary : TeaModel {
                /// <summary>
                /// <para>The number of authorized cores allocated to the member.</para>
                /// 
                /// <b>Example:</b>
                /// <para>6</para>
                /// </summary>
                [NameInMap("CoreCount")]
                [Validation(Required=false)]
                public long? CoreCount { get; set; }

                /// <summary>
                /// <para>The number of authorized instances allocated to the member.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("EcsCount")]
                [Validation(Required=false)]
                public long? EcsCount { get; set; }

                /// <summary>
                /// <para>The Security Center edition of the member accounts. Valid values:  </para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: Free Edition </description></item>
                /// <item><description><b>3</b>: Enterprise Edition</description></item>
                /// <item><description><b>5</b>: Premium Edition</description></item>
                /// <item><description><b>6</b>: Anti-virus Edition    </description></item>
                /// <item><description><b>7</b>: Ultimate Edition   </description></item>
                /// <item><description><b>8</b>: Multiple editions   </description></item>
                /// <item><description><b>10</b>: Value-added services only</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public int? Version { get; set; }

            }

            /// <summary>
            /// <para>The number of web tamper-proofing authorizations allocated to the member.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("WebLockCapacity")]
            [Validation(Required=false)]
            public long? WebLockCapacity { get; set; }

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

    }

}
