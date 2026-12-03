// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The response result.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetProjectResponseBodyData Data { get; set; }
        public class GetProjectResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The project description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BI_Analysis</para>
            /// </summary>
            [NameInMap("comment")]
            [Validation(Required=false)]
            public string Comment { get; set; }

            /// <summary>
            /// <para>The total storage capacity. The current storage size of the project. This storage size is consistent with the billing metric, which represents the logical storage size after collection and compression at the project level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16489027</para>
            /// </summary>
            [NameInMap("costStorage")]
            [Validation(Required=false)]
            public string CostStorage { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1704380838000</para>
            /// </summary>
            [NameInMap("createdTime")]
            [Validation(Required=false)]
            public long? CreatedTime { get; set; }

            /// <summary>
            /// <para>The default compute quota. This quota is used to allocate compute resources. If no compute quota is specified, jobs initiated by this project consume the default quota resources. For more information about compute resources, see &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/use-of-computing-resources">Use of compute resources</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/use-of-computing-resources">Use of compute resources</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>os_PayAsYouGoQuota</para>
            /// </summary>
            [NameInMap("defaultQuota")]
            [Validation(Required=false)]
            public string DefaultQuota { get; set; }

            /// <summary>
            /// <para>The IP address whitelist.</para>
            /// </summary>
            [NameInMap("ipWhiteList")]
            [Validation(Required=false)]
            public GetProjectResponseBodyDataIpWhiteList IpWhiteList { get; set; }
            public class GetProjectResponseBodyDataIpWhiteList : TeaModel {
                /// <summary>
                /// <para>The IP address whitelist for the Internet and cloud service interconnection network.</para>
                /// <remarks>
                /// <para>If you configure only the IP address whitelist for the Internet and cloud service interconnection network, access from the Internet and cloud service interconnection network is restricted by the configuration, and all access from VPCs is prohibited.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>10.88.111.3</para>
                /// </summary>
                [NameInMap("ipList")]
                [Validation(Required=false)]
                public string IpList { get; set; }

                /// <summary>
                /// <para>The IP address whitelist for VPCs.</para>
                /// <remarks>
                /// <para>If you configure only the IP address whitelist for VPCs, access from VPCs is restricted by the configuration, and all access from the Internet and cloud service interconnection network is prohibited.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>10.88.111.3</para>
                /// </summary>
                [NameInMap("vpcIpList")]
                [Validation(Required=false)]
                public string VpcIpList { get; set; }

            }

            /// <summary>
            /// <para>The name of the project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>odps_project</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The account information of the project owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ALIYUN$odps****@aliyunid.com</para>
            /// </summary>
            [NameInMap("owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The billing method of the default compute quota.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PayAsYouGo</para>
            /// </summary>
            [NameInMap("productType")]
            [Validation(Required=false)]
            public string ProductType { get; set; }

            /// <summary>
            /// <para>The basic properties of the project.</para>
            /// </summary>
            [NameInMap("properties")]
            [Validation(Required=false)]
            public GetProjectResponseBodyDataProperties Properties { get; set; }
            public class GetProjectResponseBodyDataProperties : TeaModel {
                /// <summary>
                /// <para>Specifies whether full table scans are allowed in the project. Full table scans consume a large amount of resources. To improve processing efficiency, this feature is disabled by default.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("allowFullScan")]
                [Validation(Required=false)]
                public bool? AllowFullScan { get; set; }

                /// <summary>
                /// <para>The quota for automatic materialized views, in GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("autoMvQuotaGb")]
                [Validation(Required=false)]
                public long? AutoMvQuotaGb { get; set; }

                /// <summary>
                /// <para>The parent group of the data transfer service resource group bound to the project. You can ignore this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Default_p</para>
                /// </summary>
                [NameInMap("elderTunnelQuota")]
                [Validation(Required=false)]
                public string ElderTunnelQuota { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable automatic materialized views.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enableAutoMv")]
                [Validation(Required=false)]
                public bool? EnableAutoMv { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable data masking.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enableDataMasking")]
                [Validation(Required=false)]
                public bool? EnableDataMasking { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the DECIMAL data type of MaxCompute 2.0 for the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enableDecimal2")]
                [Validation(Required=false)]
                public bool? EnableDecimal2 { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable disaster recovery.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enableDr")]
                [Validation(Required=false)]
                public bool? EnableDr { get; set; }

                /// <summary>
                /// <para>Specifies whether to forcibly enable the external table cache.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enableFdcCacheForce")]
                [Validation(Required=false)]
                public bool? EnableFdcCacheForce { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/tiered-storage">tiered storage</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/tiered-storage">tiered storage</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enableTieredStorage")]
                [Validation(Required=false)]
                public bool? EnableTieredStorage { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable routing for the data transfer EPS resource group. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Data transfer tasks submitted by default in this project use the bound data transfer EPS resource group.</description></item>
                /// <item><description>false: Data transfer tasks submitted by default in this project use the shared data transfer EPS resource group.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enableTunnelQuotaRoute")]
                [Validation(Required=false)]
                public bool? EnableTunnelQuotaRoute { get; set; }

                /// <summary>
                /// <para>The storage encryption properties.</para>
                /// </summary>
                [NameInMap("encryption")]
                [Validation(Required=false)]
                public GetProjectResponseBodyDataPropertiesEncryption Encryption { get; set; }
                public class GetProjectResponseBodyDataPropertiesEncryption : TeaModel {
                    /// <summary>
                    /// <para>The data encryption algorithm supported by the key. Valid values: AES256, AESCTR, and RC4.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AES256</para>
                    /// </summary>
                    [NameInMap("algorithm")]
                    [Validation(Required=false)]
                    public string Algorithm { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to enable data encryption for the project. For more information about data encryption, see &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/security-and-compliance/storage-encryption">Storage encryption</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/security-and-compliance/storage-encryption">Storage encryption</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enable")]
                    [Validation(Required=false)]
                    public bool? Enable { get; set; }

                    /// <summary>
                    /// <para>The type of key used for data encryption. Valid values: MaxCompute Default Key and BYOK. The MaxCompute Default Key is a default key created internally by MaxCompute. BYOK stands for Bring Your Own Key.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dafault</para>
                    /// </summary>
                    [NameInMap("key")]
                    [Validation(Required=false)]
                    public string Key { get; set; }

                }

                /// <summary>
                /// <para>The properties of the external project.</para>
                /// </summary>
                [NameInMap("externalProjectProperties")]
                [Validation(Required=false)]
                public GetProjectResponseBodyDataPropertiesExternalProjectProperties ExternalProjectProperties { get; set; }
                public class GetProjectResponseBodyDataPropertiesExternalProjectProperties : TeaModel {
                    /// <summary>
                    /// <para>The ID of the external data catalog.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>catalog_example</para>
                    /// </summary>
                    [NameInMap("externalCatalogId")]
                    [Validation(Required=false)]
                    public string ExternalCatalogId { get; set; }

                    /// <summary>
                    /// <para>The name of the external server.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>foreign_server_example</para>
                    /// </summary>
                    [NameInMap("foreignServerName")]
                    [Validation(Required=false)]
                    public string ForeignServerName { get; set; }

                    /// <summary>
                    /// <para>The external server type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>paimon_dlf</para>
                    /// </summary>
                    [NameInMap("foreignServerType")]
                    [Validation(Required=false)]
                    public string ForeignServerType { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the project is a &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/lake-warehouse-integrated-2-0-use-guide">Data Lakehouse Solution 2.0</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/lake-warehouse-integrated-2-0-use-guide">Data Lakehouse Solution 2.0</a> external project.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("isExternalCatalogBound")]
                    [Validation(Required=false)]
                    public string IsExternalCatalogBound { get; set; }

                    /// <summary>
                    /// <para>The table format of the external project.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>paimon</para>
                    /// </summary>
                    [NameInMap("tableFormat")]
                    [Validation(Required=false)]
                    public string TableFormat { get; set; }

                    [NameInMap("warehouse")]
                    [Validation(Required=false)]
                    public string Warehouse { get; set; }

                }

                /// <summary>
                /// <para>The external table cache quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fdc_quota</para>
                /// </summary>
                [NameInMap("fdcQuota")]
                [Validation(Required=false)]
                public string FdcQuota { get; set; }

                /// <summary>
                /// <para>The retention period of backup data, in days. During this period, you can restore the current version to any backed-up data version. Valid values: 0 to 30. Default value: 1. A value of 0 indicates that the backup feature is disabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("retentionDays")]
                [Validation(Required=false)]
                public long? RetentionDays { get; set; }

                /// <summary>
                /// <para>The maximum consumption threshold for a single SQL statement. Unit: scanned data volume (GB) × complexity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1500</para>
                /// </summary>
                [NameInMap("sqlMeteringMax")]
                [Validation(Required=false)]
                public string SqlMeteringMax { get; set; }

                /// <summary>
                /// <para>The &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/tiered-storage">tiered storage</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/tiered-storage">tiered storage</a> information.</para>
                /// </summary>
                [NameInMap("storageTierInfo")]
                [Validation(Required=false)]
                public GetProjectResponseBodyDataPropertiesStorageTierInfo StorageTierInfo { get; set; }
                public class GetProjectResponseBodyDataPropertiesStorageTierInfo : TeaModel {
                    /// <summary>
                    /// <para>The backup storage size.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>86672917</para>
                    /// </summary>
                    [NameInMap("projectBackupSize")]
                    [Validation(Required=false)]
                    public long? ProjectBackupSize { get; set; }

                    /// <summary>
                    /// <para>The total storage usage.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>56066037</para>
                    /// </summary>
                    [NameInMap("projectTotalSize")]
                    [Validation(Required=false)]
                    public long? ProjectTotalSize { get; set; }

                    /// <summary>
                    /// <para>The &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/tiered-storage">tiered storage</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/tiered-storage">tiered storage</a> information.</para>
                    /// </summary>
                    [NameInMap("storageTierSize")]
                    [Validation(Required=false)]
                    public GetProjectResponseBodyDataPropertiesStorageTierInfoStorageTierSize StorageTierSize { get; set; }
                    public class GetProjectResponseBodyDataPropertiesStorageTierInfoStorageTierSize : TeaModel {
                        /// <summary>
                        /// <para>The long-term storage usage.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>21764917</para>
                        /// </summary>
                        [NameInMap("longTermSize")]
                        [Validation(Required=false)]
                        public long? LongTermSize { get; set; }

                        /// <summary>
                        /// <para>The low-frequency storage usage.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>767693</para>
                        /// </summary>
                        [NameInMap("lowFrequencySize")]
                        [Validation(Required=false)]
                        public long? LowFrequencySize { get; set; }

                        /// <summary>
                        /// <para>The standard storage usage.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>27649172</para>
                        /// </summary>
                        [NameInMap("standardSize")]
                        [Validation(Required=false)]
                        public long? StandardSize { get; set; }

                    }

                }

                /// <summary>
                /// <para>The lifecycle properties of tables.</para>
                /// </summary>
                [NameInMap("tableLifecycle")]
                [Validation(Required=false)]
                public GetProjectResponseBodyDataPropertiesTableLifecycle TableLifecycle { get; set; }
                public class GetProjectResponseBodyDataPropertiesTableLifecycle : TeaModel {
                    /// <summary>
                    /// <para>The lifecycle type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>mandatory</b>: The LIFECYCLE clause is required. You must specify a lifecycle for the table.</description></item>
                    /// <item><description><b>optional</b>: The LIFECYCLE clause is optional when you create a table. If you do not specify a lifecycle for the table, the table remains valid permanently.</description></item>
                    /// <item><description><b>inherit</b>: If you do not specify a lifecycle when you create a table, the lifecycle of the table is set to the value of odps.table.lifecycle.value.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>optional</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The lifecycle of the table, in days. Valid values: 1 to 37231. Default value: 37231.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>37231</para>
                    /// </summary>
                    [NameInMap("value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/tiered-storage#f61fc9db76nna">tiered storage lifecycle rules</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/tiered-storage#f61fc9db76nna">tiered storage lifecycle rules</a> properties. After configuration, the system automatically triggers the conversion of tiered storage types based on these rules.</para>
                /// </summary>
                [NameInMap("tableLifecycleConfig")]
                [Validation(Required=false)]
                public GetProjectResponseBodyDataPropertiesTableLifecycleConfig TableLifecycleConfig { get; set; }
                public class GetProjectResponseBodyDataPropertiesTableLifecycleConfig : TeaModel {
                    /// <summary>
                    /// <para>The long-term storage identifier.</para>
                    /// </summary>
                    [NameInMap("TierToLongterm")]
                    [Validation(Required=false)]
                    public GetProjectResponseBodyDataPropertiesTableLifecycleConfigTierToLongterm TierToLongterm { get; set; }
                    public class GetProjectResponseBodyDataPropertiesTableLifecycleConfigTierToLongterm : TeaModel {
                        /// <summary>
                        /// <para>The number of days after the last data access time before the setting is automatically applied. This corresponds to the LastAccessTime of the table or partition.</para>
                        /// <remarks>
                        /// <para>If the LastAccessTime of the table or partition is empty:</para>
                        /// <list type="bullet">
                        /// <item><description>For tables or partitions created before October 1, 2023, the calculation defaults to 00:00:00 on October 1, 2023, in the UTC+0 time zone.</description></item>
                        /// <item><description>For tables or partitions created after October 1, 2023, if the data has never been accessed, the calculation is based on the CreateTime.</description></item>
                        /// </list>
                        /// </remarks>
                        /// 
                        /// <b>Example:</b>
                        /// <para>180</para>
                        /// </summary>
                        [NameInMap("DaysAfterLastAccessGreaterThan")]
                        [Validation(Required=false)]
                        public long? DaysAfterLastAccessGreaterThan { get; set; }

                        /// <summary>
                        /// <para>The number of days after the last data modification time before the setting is automatically applied. This corresponds to the LastModifiedTime of the table or partition.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>180</para>
                        /// </summary>
                        [NameInMap("DaysAfterLastModificationGreaterThan")]
                        [Validation(Required=false)]
                        public long? DaysAfterLastModificationGreaterThan { get; set; }

                        /// <summary>
                        /// <para>The number of days since the last storage tier conversion.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("DaysAfterLastTierModificationGreaterThan")]
                        [Validation(Required=false)]
                        public long? DaysAfterLastTierModificationGreaterThan { get; set; }

                    }

                    /// <summary>
                    /// <para>The low-frequency storage identifier.</para>
                    /// </summary>
                    [NameInMap("TierToLowFrequency")]
                    [Validation(Required=false)]
                    public GetProjectResponseBodyDataPropertiesTableLifecycleConfigTierToLowFrequency TierToLowFrequency { get; set; }
                    public class GetProjectResponseBodyDataPropertiesTableLifecycleConfigTierToLowFrequency : TeaModel {
                        /// <summary>
                        /// <para>The number of days after the last data access time before the setting is automatically applied. This corresponds to the LastAccessTime of the table or partition.</para>
                        /// <remarks>
                        /// <para>If the LastAccessTime of the table or partition is empty:</para>
                        /// <list type="bullet">
                        /// <item><description>For tables or partitions created before October 1, 2023, the calculation defaults to 00:00:00 on October 1, 2023, in the UTC+0 time zone.</description></item>
                        /// <item><description>For tables or partitions created after October 1, 2023, if the data has never been accessed, the calculation is based on the CreateTime.</description></item>
                        /// </list>
                        /// </remarks>
                        /// 
                        /// <b>Example:</b>
                        /// <para>30</para>
                        /// </summary>
                        [NameInMap("DaysAfterLastAccessGreaterThan")]
                        [Validation(Required=false)]
                        public long? DaysAfterLastAccessGreaterThan { get; set; }

                        /// <summary>
                        /// <para>The number of days after the last data modification time before the setting is automatically applied. This corresponds to the LastModifiedTime of the table or partition.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>30</para>
                        /// </summary>
                        [NameInMap("DaysAfterLastModificationGreaterThan")]
                        [Validation(Required=false)]
                        public long? DaysAfterLastModificationGreaterThan { get; set; }

                        /// <summary>
                        /// <para>The number of days since the last storage tier conversion.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("DaysAfterLastTierModificationGreaterThan")]
                        [Validation(Required=false)]
                        public long? DaysAfterLastTierModificationGreaterThan { get; set; }

                    }

                }

                /// <summary>
                /// <para>The time zone of the project, which is the odps.sql.timezone property.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Asia/Shanghai</para>
                /// </summary>
                [NameInMap("timezone")]
                [Validation(Required=false)]
                public string Timezone { get; set; }

                /// <summary>
                /// <para>The &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/overview-of-dts">data transfer service</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/overview-of-dts">data transfer service</a> resource group bound to the project. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Default (shared data transfer EPS resource group): The project is not allowed to use subscription data transfer EPS resource groups. Regardless of the default data transfer EPS resource group configuration, data transfer tasks submitted by default in this project automatically use the Default resource group.</description></item>
                /// <item><description>Subscription data transfer EPS resource group: The project is allowed to use subscription data transfer EPS resource groups.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Default</para>
                /// </summary>
                [NameInMap("tunnelQuota")]
                [Validation(Required=false)]
                public string TunnelQuota { get; set; }

                /// <summary>
                /// <para>The data type edition. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: MaxCompute V1.0 data type edition.</description></item>
                /// <item><description><b>2</b>: MaxCompute V2.0 data type edition.</description></item>
                /// <item><description><b>hive</b>: Hive-compatible data type edition.
                /// For more information about the differences among the three data type editions, see &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/data-type-editions">Data type editions</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/data-type-editions">Data type editions</a>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2.0</para>
                /// </summary>
                [NameInMap("typeSystem")]
                [Validation(Required=false)]
                public string TypeSystem { get; set; }

            }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The instance ID and billing method of the default compute quota.</para>
            /// </summary>
            [NameInMap("saleTag")]
            [Validation(Required=false)]
            public GetProjectResponseBodyDataSaleTag SaleTag { get; set; }
            public class GetProjectResponseBodyDataSaleTag : TeaModel {
                /// <summary>
                /// <para>The instance ID of the default compute quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>b7afb7d1-<b><b>-</b></b>-****-c393669c307b</para>
                /// </summary>
                [NameInMap("resourceId")]
                [Validation(Required=false)]
                public string ResourceId { get; set; }

                /// <summary>
                /// <para>The billing method of the default compute quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PayAsYouGo</para>
                /// </summary>
                [NameInMap("resourceType")]
                [Validation(Required=false)]
                public string ResourceType { get; set; }

            }

            /// <summary>
            /// <para>The permission properties.</para>
            /// </summary>
            [NameInMap("securityProperties")]
            [Validation(Required=false)]
            public GetProjectResponseBodyDataSecurityProperties SecurityProperties { get; set; }
            public class GetProjectResponseBodyDataSecurityProperties : TeaModel {
                /// <summary>
                /// <para>Specifies whether to use the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/download-control">download control</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/label-based-access-control">download control</a> feature. By default, this feature is disabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("enableDownloadPrivilege")]
                [Validation(Required=false)]
                public bool? EnableDownloadPrivilege { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable IAM permissions. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enabled.</description></item>
                /// <item><description>false: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("enableNamespacePrivilege")]
                [Validation(Required=false)]
                public bool? EnableNamespacePrivilege { get; set; }

                /// <summary>
                /// <para>Specifies whether to use the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/label-based-access-control">label-based access control</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/label-based-access-control">label-based access control</a> feature. By default, this feature is disabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("labelSecurity")]
                [Validation(Required=false)]
                public bool? LabelSecurity { get; set; }

                /// <summary>
                /// <para>Specifies whether to allow object creators to have access permissions on the objects. By default, this is allowed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("objectCreatorHasAccessPermission")]
                [Validation(Required=false)]
                public bool? ObjectCreatorHasAccessPermission { get; set; }

                /// <summary>
                /// <para>Specifies whether to allow object creators to have authorization permissions on the objects. By default, this is allowed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("objectCreatorHasGrantPermission")]
                [Validation(Required=false)]
                public bool? ObjectCreatorHasGrantPermission { get; set; }

                /// <summary>
                /// <para>The &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/security-and-compliance/project-data-protection">project data protection</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/security-and-compliance/project-data-protection">project data protection</a> properties.</para>
                /// </summary>
                [NameInMap("projectProtection")]
                [Validation(Required=false)]
                public GetProjectResponseBodyDataSecurityPropertiesProjectProtection ProjectProtection { get; set; }
                public class GetProjectResponseBodyDataSecurityPropertiesProjectProtection : TeaModel {
                    /// <summary>
                    /// <para>If project data protection is enabled, you can configure exceptions or trusted projects to allow specified users to transfer data of specified objects to specified projects. All scenarios described in the exception policy can bypass the data protection mechanism.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{
                    ///       &quot;Version&quot;: &quot;1&quot;,
                    ///       &quot;Statement&quot;: [
                    ///             {
                    ///                   &quot;Effect&quot;: &quot;Allow&quot;,
                    ///                   &quot;Principal&quot;: &quot;&quot;,
                    ///                   &quot;Action&quot;: [
                    ///                         &quot;odps:[, , ...]&quot;
                    ///                   ],
                    ///                   &quot;Resource&quot;: &quot;acs:odps:*:&quot;,
                    ///                   &quot;Condition&quot;: {
                    ///                         &quot;StringEquals&quot;: {
                    ///                               &quot;odps:TaskType&quot;: [
                    ///                                     &quot;&quot;
                    ///                               ]
                    ///                         }
                    ///                   }
                    ///             }
                    ///       ]
                    /// }</para>
                    /// </summary>
                    [NameInMap("exceptionPolicy")]
                    [Validation(Required=false)]
                    public string ExceptionPolicy { get; set; }

                    /// <summary>
                    /// <para>The enabling status of the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/security-and-compliance/project-data-protection">project data protection</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/security-and-compliance/project-data-protection">project data protection</a> mechanism for the project, which prohibits or allows the data stream to flow out of the project. By default, this mechanism is disabled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("protected")]
                    [Validation(Required=false)]
                    public bool? Protected { get; set; }

                }

                /// <summary>
                /// <para>Specifies whether to use the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/acl-based-access-control">ACL-based access control</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/acl-based-access-control">ACL-based access control</a> feature. By default, this feature is enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("usingAcl")]
                [Validation(Required=false)]
                public bool? UsingAcl { get; set; }

                /// <summary>
                /// <para>Specifies whether to use the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/policy-based-access-control-1">policy-based access control</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/policy-based-access-control-1">policy-based access control</a> feature. By default, this feature is enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("usingPolicy")]
                [Validation(Required=false)]
                public bool? UsingPolicy { get; set; }

            }

            /// <summary>
            /// <para>The project status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>AVAILABLE</b>: Normal.</description></item>
            /// <item><description><b>READONLY</b>: Read-only.</description></item>
            /// <item><description><b>FROZEN</b>: Frozen.</description></item>
            /// <item><description><b>DELETING</b>: Deleting.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AVAILABLE</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The list of members in the Super_Administrator role of the project.</para>
            /// </summary>
            [NameInMap("superAdmins")]
            [Validation(Required=false)]
            public List<string> SuperAdmins { get; set; }

            /// <summary>
            /// <para>Indicates whether schema-based storage is supported. MaxCompute supports schemas, which reside under projects and categorize objects such as tables, resources, and UDFs. A project can contain multiple schemas. For more information, see &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/user-guide/schema-related-operations">Schema operations</a>
            /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/user-guide/schema-related-operations">Schema operations</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("threeTierModel")]
            [Validation(Required=false)]
            public bool? ThreeTierModel { get; set; }

            /// <summary>
            /// <para>The project type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>managed</b>: Internal project.</description></item>
            /// <item><description><b>external</b>: External project.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>managed</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OBJECT_NOT_EXIST</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This object does not exist.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// <list type="bullet">
        /// <item><description>1xx: Informational response. The request was received and is being processed.</description></item>
        /// <item><description>2xx: Success. The request was successfully received, understood, and accepted by the server.</description></item>
        /// <item><description>3xx: Redirection. The request was redirected, and further action is required to complete it.</description></item>
        /// <item><description>4xx: Client error. The request contains invalid parameters or bad syntax, or cannot be fulfilled.</description></item>
        /// <item><description>5xx: Server error. The server failed to fulfill the request due to other reasons.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0b87b7b316643495896551555e855b</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
