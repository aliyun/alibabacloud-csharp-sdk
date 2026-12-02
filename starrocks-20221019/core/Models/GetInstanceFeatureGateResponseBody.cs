// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Starrocks20221019.Models
{
    public class GetInstanceFeatureGateResponseBody : TeaModel {
        /// <summary>
        /// <para>AccessDeniedDetail</para>
        /// 
        /// <b>Example:</b>
        /// <para>{     &quot;PolicyType&quot;: &quot;AccountLevelIdentityBasedPolicy&quot;,     &quot;AuthPrincipalOwnerId&quot;: &quot;xxx&quot;,     &quot;EncodedDiagnosticMessage&quot;: &quot;xxx&quot;,     &quot;AuthPrincipalType&quot;: &quot;xxx&quot;,     &quot;AuthPrincipalDisplayName&quot;: &quot;xxx&quot;,     &quot;NoPermissionType&quot;: &quot;ImplicitDeny&quot;,     &quot;AuthAction&quot;: &quot;sr:xxx&quot;   }</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetInstanceFeatureGateResponseBodyData Data { get; set; }
        public class GetInstanceFeatureGateResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Specifies whether controlling the restart process from the console is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ConsoleControlRestart")]
            [Validation(Required=false)]
            public bool? ConsoleControlRestart { get; set; }

            /// <summary>
            /// <para>Specifies whether managing materialized views is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableManageMv")]
            [Validation(Required=false)]
            public bool? EnableManageMv { get; set; }

            /// <summary>
            /// <para>Specifies whether fully managed security groups are supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("FullManagedSecurityGroup")]
            [Validation(Required=false)]
            public bool? FullManagedSecurityGroup { get; set; }

            /// <summary>
            /// <para>Specifies whether mounting DLF meta tokens is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("MountDlfMetaToken")]
            [Validation(Required=false)]
            public bool? MountDlfMetaToken { get; set; }

            /// <summary>
            /// <para>The list of added configuration types.</para>
            /// </summary>
            [NameInMap("SupportAddConfigTypes")]
            [Validation(Required=false)]
            public List<string> SupportAddConfigTypes { get; set; }

            /// <summary>
            /// <para>Specifies whether data backup is supported. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Data backup is supported.</description></item>
            /// <item><description><b>2</b>: Data backup is not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportBackup")]
            [Validation(Required=false)]
            public bool? SupportBackup { get; set; }

            /// <summary>
            /// <para>Specifies whether instances with free compute resources can be converted to pay-as-you-go instances. A value of true indicates that the conversion is supported. A value of false indicates that the conversion is not supported.</para>
            /// </summary>
            [NameInMap("SupportConvertComputeFreeToPostPaid")]
            [Validation(Required=false)]
            public bool? SupportConvertComputeFreeToPostPaid { get; set; }

            /// <summary>
            /// <para>Specifies whether creating agents is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportCreateAgent")]
            [Validation(Required=false)]
            public bool? SupportCreateAgent { get; set; }

            /// <summary>
            /// <para>Specifies whether creating compute groups of instance types other than standard is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportCreateNonStandardNodeGroup")]
            [Validation(Required=false)]
            public bool? SupportCreateNonStandardNodeGroup { get; set; }

            /// <summary>
            /// <para>Specifies whether elastic ephemeral disks are supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportEed")]
            [Validation(Required=false)]
            public bool? SupportEed { get; set; }

            /// <summary>
            /// <para>Specifies whether AI functions are supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportEnableAi")]
            [Validation(Required=false)]
            public bool? SupportEnableAi { get; set; }

            /// <summary>
            /// <para>Specifies whether enabling SSL is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportEnableSSL")]
            [Validation(Required=false)]
            public bool? SupportEnableSSL { get; set; }

            /// <summary>
            /// <para>Specifies whether fast restart is supported during configuration changes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportFastModeModifyConfig")]
            [Validation(Required=false)]
            public bool? SupportFastModeModifyConfig { get; set; }

            /// <summary>
            /// <para>Specifies whether modifying resources by using fast restart is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportFastModeModifyResource")]
            [Validation(Required=false)]
            public bool? SupportFastModeModifyResource { get; set; }

            /// <summary>
            /// <para>Specifies whether fast restart is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportFastRestart")]
            [Validation(Required=false)]
            public bool? SupportFastRestart { get; set; }

            /// <summary>
            /// <para>Specifies whether FE gateways are supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportFeGateway")]
            [Validation(Required=false)]
            public bool? SupportFeGateway { get; set; }

            /// <summary>
            /// <para>Specifies whether custom domain names are supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportHostAlias")]
            [Validation(Required=false)]
            public bool? SupportHostAlias { get; set; }

            /// <summary>
            /// <para>Specifies whether modifying the time zone is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportModifyTimezone")]
            [Validation(Required=false)]
            public bool? SupportModifyTimezone { get; set; }

            /// <summary>
            /// <para>Specifies whether deploying Observers across multiple zones is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportMultiAZ")]
            [Validation(Required=false)]
            public bool? SupportMultiAZ { get; set; }

            /// <summary>
            /// <para>Specifies whether using compute nodes is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("UseComputeNode")]
            [Validation(Required=false)]
            public bool? UseComputeNode { get; set; }

            /// <summary>
            /// <para>The reason code for why KV compute groups cannot be created. This parameter is empty if KV compute groups are supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>UNSUPPORTED_VERSION</para>
            /// </summary>
            [NameInMap("kvComputeGroupUnavailableReason")]
            [Validation(Required=false)]
            public string KvComputeGroupUnavailableReason { get; set; }

            /// <summary>
            /// <para>The list of reserved managed KV volume sets. This list is not returned in the current version.</para>
            /// </summary>
            [NameInMap("managedKvVolumeSets")]
            [Validation(Required=false)]
            public List<GetInstanceFeatureGateResponseBodyDataManagedKvVolumeSets> ManagedKvVolumeSets { get; set; }
            public class GetInstanceFeatureGateResponseBodyDataManagedKvVolumeSets : TeaModel {
                /// <summary>
                /// <para>The name of the data storage volume in the volume set.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_data_volume</para>
                /// </summary>
                [NameInMap("dataVolume")]
                [Validation(Required=false)]
                public string DataVolume { get; set; }

                /// <summary>
                /// <para>The ID of the reserved volume set.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-volume-set</para>
                /// </summary>
                [NameInMap("setId")]
                [Validation(Required=false)]
                public string SetId { get; set; }

                /// <summary>
                /// <para>The name of the write-ahead log storage volume in the volume set.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_wal_volume</para>
                /// </summary>
                [NameInMap("walVolume")]
                [Validation(Required=false)]
                public string WalVolume { get; set; }

                /// <summary>
                /// <para>The name of the compute group associated with the volume set.</para>
                /// 
                /// <b>Example:</b>
                /// <para>analytics</para>
                /// </summary>
                [NameInMap("warehouseName")]
                [Validation(Required=false)]
                public string WarehouseName { get; set; }

            }

            /// <summary>
            /// <para>The reason code for why multimodal compute groups cannot be created. This parameter is empty if multimodal compute groups are supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>UNSUPPORTED_VERSION</para>
            /// </summary>
            [NameInMap("multimodalComputeGroupUnavailableReason")]
            [Validation(Required=false)]
            public string MultimodalComputeGroupUnavailableReason { get; set; }

            /// <summary>
            /// <para>Specifies whether Compaction Service is supported.</para>
            /// </summary>
            [NameInMap("supportCompactionService")]
            [Validation(Required=false)]
            public bool? SupportCompactionService { get; set; }

            /// <summary>
            /// <para>Specifies whether the Compaction Service whitelist feature is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("supportCompactionServiceWhiteList")]
            [Validation(Required=false)]
            public bool? SupportCompactionServiceWhiteList { get; set; }

            /// <summary>
            /// <para>Specifies whether the current instance supports creating KV compute groups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("supportKvComputeGroup")]
            [Validation(Required=false)]
            public bool? SupportKvComputeGroup { get; set; }

            /// <summary>
            /// <para>Specifies whether load-based auto scaling rules are supported.</para>
            /// </summary>
            [NameInMap("supportLoadBasedAutoScaling")]
            [Validation(Required=false)]
            public bool? SupportLoadBasedAutoScaling { get; set; }

            /// <summary>
            /// <para>Specifies whether the current instance supports creating multimodal compute groups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("supportMultimodalComputeGroup")]
            [Validation(Required=false)]
            public bool? SupportMultimodalComputeGroup { get; set; }

            /// <summary>
            /// <para>Specifies whether the software version of the current instance supports configuring separate data disks and write-ahead log disks for KV compute groups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("supportSplitKvDisks")]
            [Validation(Required=false)]
            public bool? SupportSplitKvDisks { get; set; }

            /// <summary>
            /// <para>The types of compute groups that can be created in the current DPI engine version.</para>
            /// </summary>
            [NameInMap("supportedWarehouseTypes")]
            [Validation(Required=false)]
            public List<string> SupportedWarehouseTypes { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParams</para>
        /// </summary>
        [NameInMap("ErrCode")]
        [Validation(Required=false)]
        public string ErrCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid params: [instance not exists].</para>
        /// </summary>
        [NameInMap("ErrMessage")]
        [Validation(Required=false)]
        public string ErrMessage { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B67D142D-D54E-184F-A306-22BDC01B2XXX</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
