// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Milvus20231012.Models
{
    public class UpdateInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("autoBackup")]
        [Validation(Required=false)]
        public bool? AutoBackup { get; set; }

        /// <summary>
        /// <para>Specifies whether automatic payment is enabled for the order.</para>
        /// </summary>
        [NameInMap("autoPay")]
        [Validation(Required=false)]
        public bool? AutoPay { get; set; }

        /// <summary>
        /// <para>The component information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;type&quot;:&quot;standalone_pro&quot;,&quot;replica&quot;:1,&quot;cuNum&quot;:8,&quot;cuType&quot;:&quot;general&quot;}]</para>
        /// </summary>
        [NameInMap("components")]
        [Validation(Required=false)]
        public List<UpdateInstanceRequestComponents> Components { get; set; }
        public class UpdateInstanceRequestComponents : TeaModel {
            /// <summary>
            /// <para>The number of compute units (CUs).</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("cuNum")]
            [Validation(Required=false)]
            public int? CuNum { get; set; }

            /// <summary>
            /// <para>The CU type. A value of general indicates a 1:4 ratio, and a value of ram indicates a 1:8 ratio.</para>
            /// 
            /// <b>Example:</b>
            /// <para>general</para>
            /// </summary>
            [NameInMap("cuType")]
            [Validation(Required=false)]
            public string CuType { get; set; }

            /// <summary>
            /// <para>The data disk configuration for QueryNode. This parameter is supported only when type is set to query.</para>
            /// </summary>
            [NameInMap("dataDisk")]
            [Validation(Required=false)]
            public UpdateInstanceRequestComponentsDataDisk DataDisk { get; set; }
            public class UpdateInstanceRequestComponentsDataDisk : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable the data disk for QueryNode.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The performance level of the ESSD. Valid values: PL0, PL1, PL2, and PL3. If StorageClass is not specified, this field is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PL1</para>
                /// </summary>
                [NameInMap("performanceLevel")]
                [Validation(Required=false)]
                public string PerformanceLevel { get; set; }

                /// <summary>
                /// <para>The size of the data disk. Unit: GiB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("size")]
                [Validation(Required=false)]
                public int? Size { get; set; }

                /// <summary>
                /// <para>The StorageClass of the data disk. Valid values: alicloud-disk-essd-pl0, alicloud-disk-essd-pl1, alicloud-disk-essd-pl2, and alicloud-disk-essd-pl3.</para>
                /// 
                /// <b>Example:</b>
                /// <para>alicloud-disk-essd-pl1</para>
                /// </summary>
                [NameInMap("storageClass")]
                [Validation(Required=false)]
                public string StorageClass { get; set; }

            }

            /// <summary>
            /// <para>The billing method of the component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>postPaid</para>
            /// </summary>
            [NameInMap("payType")]
            [Validation(Required=false)]
            public string PayType { get; set; }

            /// <summary>
            /// <para>The number of replicas.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("replica")]
            [Validation(Required=false)]
            public int? Replica { get; set; }

            /// <summary>
            /// <para>The component type.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>standalone</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The configuration information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rootCoord:\n  maxDatabaseNum: 64</para>
        /// </summary>
        [NameInMap("configuration")]
        [Validation(Required=false)]
        public string Configuration { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable high availability.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ha")]
        [Validation(Required=false)]
        public bool? Ha { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-xxxx</para>
        /// </summary>
        [NameInMap("instanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The instance name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>milvus-test</para>
        /// </summary>
        [NameInMap("instanceName")]
        [Validation(Required=false)]
        public string InstanceName { get; set; }

        /// <summary>
        /// <para>Specify the preview ID returned by the QueryPrice operation for an automatic price query. If the configuration changes or the preview expires, you must query the price again.</para>
        /// 
        /// <b>Example:</b>
        /// <para>68ae2188-35ca-44a5-8a08-1caecf789d31</para>
        /// </summary>
        [NameInMap("resizePreviewId")]
        [Validation(Required=false)]
        public string ResizePreviewId { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. The value is generated by the client and must be unique across different requests. The token can contain up to 64 ASCII characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7f3a2c18-6c47-4eb7-a6bb-8432a394a620</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
