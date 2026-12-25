// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class GetDerivedIndexVersionResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code. A value of OK indicates that the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The snapshot and version information of the derived metric for a specified version. For the version number, see VersionDTO.Version.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetDerivedIndexVersionResponseBodyData Data { get; set; }
        public class GetDerivedIndexVersionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The user ID of the business owner responsible for the business definition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10002</para>
            /// </summary>
            [NameInMap("BizOwner")]
            [Validation(Required=false)]
            public string BizOwner { get; set; }

            /// <summary>
            /// <para>The display name of the business owner for this record. Use BizOwner to identify the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("BizOwnerName")]
            [Validation(Required=false)]
            public string BizOwnerName { get; set; }

            /// <summary>
            /// <para>The catalog information of the metric. When filtering by catalog, convert the Id to a string and populate the DerivedIndexFilterCriteria.IndexCatalog array.</para>
            /// </summary>
            [NameInMap("CatalogDTOS")]
            [Validation(Required=false)]
            public List<GetDerivedIndexVersionResponseBodyDataCatalogDTOS> CatalogDTOS { get; set; }
            public class GetDerivedIndexVersionResponseBodyDataCatalogDTOS : TeaModel {
                /// <summary>
                /// <para>The user ID of the business owner responsible for the business definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10002</para>
                /// </summary>
                [NameInMap("BizOwner")]
                [Validation(Required=false)]
                public string BizOwner { get; set; }

                /// <summary>
                /// <para>The display name of the business owner for this record. Use BizOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("BizOwnerName")]
                [Validation(Required=false)]
                public string BizOwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the business unit to which the record belongs. You can use this ID to limit the scope of list queries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>The Chinese name of the metric catalog displayed in the console. For the English name, see Name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>支付</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The user ID of the data owner responsible for data management.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10003</para>
                /// </summary>
                [NameInMap("DataOwner")]
                [Validation(Required=false)]
                public string DataOwner { get; set; }

                /// <summary>
                /// <para>The display name of the data owner for this record. Use DataOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("DataOwnerName")]
                [Validation(Required=false)]
                public string DataOwnerName { get; set; }

                /// <summary>
                /// <para>The business meaning or usage instructions of the metric catalog. This field can be empty if not specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Payment instructions</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The time when the record was first created. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The time when the record was last updated. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>The unique identifier of the metric catalog within its scope.</para>
                /// 
                /// <b>Example:</b>
                /// <para>620</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The user ID of the user who last modified this record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The display name of the last modifier for this record. Use LastModifier to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>The English name of the metric catalog. To display the Chinese name, read Cn.</para>
                /// 
                /// <b>Example:</b>
                /// <para>payment</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The user ID of the O&amp;M owner responsible for daily operations and maintenance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The display name of the O&amp;M owner for this record. Use OpsOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The user ID of the current owner. This may differ from the creator after personnel changes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The display name of the owner for this record. Use Owner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the tenant to which this record belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

            }

            /// <summary>
            /// <para>The Chinese name of the derived metric displayed in the console. For the English name, see Name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>近一天支付笔数</para>
            /// </summary>
            [NameInMap("Cn")]
            [Validation(Required=false)]
            public string Cn { get; set; }

            /// <summary>
            /// <para>The metric code saved in the business model. This is different from the outer request status code in the response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DPBHKCL04C</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: Automatic coding.</description></item>
            /// <item><description>2: Expert coding.</description></item>
            /// <item><description>3: External table registration.</description></item>
            /// <item><description>4: Dedicated for derived metrics.
            /// The registration type may be returned when querying history records.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ComputeType")]
            [Validation(Required=false)]
            public int? ComputeType { get; set; }

            /// <summary>
            /// <para>Indicates whether the metric is materialized. A value of true indicates that the metric is materialized as a field. To check whether a corresponding version exists in the production environment, see HasProd.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ConstructionFlag")]
            [Validation(Required=false)]
            public bool? ConstructionFlag { get; set; }

            /// <summary>
            /// <para>The information about the data domain to which the metric belongs, including the current level ID, name, and parent data domain ID. You can use this information to locate the business ownership.</para>
            /// </summary>
            [NameInMap("DataDomain")]
            [Validation(Required=false)]
            public GetDerivedIndexVersionResponseBodyDataDataDomain DataDomain { get; set; }
            public class GetDerivedIndexVersionResponseBodyDataDataDomain : TeaModel {
                /// <summary>
                /// <para>The English abbreviation configured for the data domain. You can use it to identify the data domain part in the naming.</para>
                /// 
                /// <b>Example:</b>
                /// <para>trd</para>
                /// </summary>
                [NameInMap("Abbreviation")]
                [Validation(Required=false)]
                public string Abbreviation { get; set; }

                /// <summary>
                /// <para>The user ID of the business owner responsible for the business definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10002</para>
                /// </summary>
                [NameInMap("BizOwner")]
                [Validation(Required=false)]
                public string BizOwner { get; set; }

                /// <summary>
                /// <para>The display name of the business owner for this record. Use BizOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("BizOwnerName")]
                [Validation(Required=false)]
                public string BizOwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the business unit to which the record belongs. You can use this ID to limit the scope of list queries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>The Chinese name of the data domain displayed in the user interface. For the corresponding English name, see Name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>交易</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The user ID of the data owner responsible for data management.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10003</para>
                /// </summary>
                [NameInMap("DataOwner")]
                [Validation(Required=false)]
                public string DataOwner { get; set; }

                /// <summary>
                /// <para>The display name of the data owner for this record. Use DataOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("DataOwnerName")]
                [Validation(Required=false)]
                public string DataOwnerName { get; set; }

                /// <summary>
                /// <para>The business meaning or usage instructions of the data domain. This field can be empty if not specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Transaction description</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The Chinese path containing the names of parent data domains.</para>
                /// 
                /// <b>Example:</b>
                /// <para>交易/支付</para>
                /// </summary>
                [NameInMap("FullCn")]
                [Validation(Required=false)]
                public string FullCn { get; set; }

                /// <summary>
                /// <para>The English path containing the names of parent data domains.</para>
                /// 
                /// <b>Example:</b>
                /// <para>trade/payment</para>
                /// </summary>
                [NameInMap("FullName")]
                [Validation(Required=false)]
                public string FullName { get; set; }

                /// <summary>
                /// <para>The time when the record was first created. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The time when the record was last updated. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>The unique identifier of the data domain within its scope.</para>
                /// 
                /// <b>Example:</b>
                /// <para>214510</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The user ID of the user who last modified this record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The display name of the last modifier for this record. Use LastModifier to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>The English name of the data domain. To display the Chinese name, read the Cn field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0a</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The user ID of the O&amp;M owner responsible for daily operations and maintenance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The display name of the O&amp;M owner for this record. Use OpsOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The user ID of the current owner. This may differ from the creator after personnel changes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The display name of the owner for this record. Use Owner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the direct parent data domain used to build the data domain hierarchy. Top-level data domains may not have a parent.</para>
                /// 
                /// <b>Example:</b>
                /// <para>102</para>
                /// </summary>
                [NameInMap("ParentDataDomainId")]
                [Validation(Required=false)]
                public long? ParentDataDomainId { get; set; }

                /// <summary>
                /// <para>The ID of the tenant to which this record belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

            }

            /// <summary>
            /// <para>The ID of the data domain to which the resource belongs. This ID is used separately from the business segment ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>214510</para>
            /// </summary>
            [NameInMap("DataDomainId")]
            [Validation(Required=false)]
            public long? DataDomainId { get; set; }

            /// <summary>
            /// <para>The user ID of the data owner responsible for data management.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10003</para>
            /// </summary>
            [NameInMap("DataOwner")]
            [Validation(Required=false)]
            public string DataOwner { get; set; }

            /// <summary>
            /// <para>The display name of the data owner for this record. Use DataOwner to identify the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("DataOwnerName")]
            [Validation(Required=false)]
            public string DataOwnerName { get; set; }

            /// <summary>
            /// <para>The data type of the calculation result, such as BIGINT, DOUBLE, or STRING. The specific data type is determined by the metric definition and the computing engine.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BIGINT</para>
            /// </summary>
            [NameInMap("DataType")]
            [Validation(Required=false)]
            public string DataType { get; set; }

            /// <summary>
            /// <para>The business meaning or usage instructions of the derived metric. This field can be empty if not specified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Description of the number of payments in the last day</para>
            /// </summary>
            [NameInMap("Des")]
            [Validation(Required=false)]
            public string Des { get; set; }

            /// <summary>
            /// <para>The list of dimension IDs included in the statistical granularity. If a dimension appears multiple times, it must be distinguished by its role in the path.</para>
            /// </summary>
            [NameInMap("DimIds")]
            [Validation(Required=false)]
            public List<long?> DimIds { get; set; }

            /// <summary>
            /// <para>The scheduling frequency. Valid values: 1 (monthly), 2 (weekly), 3 (daily), 4 (hourly), and 5 (minutely). The frequency and statistical period are configured separately.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("DispatchFrequency")]
            [Validation(Required=false)]
            public int? DispatchFrequency { get; set; }

            /// <summary>
            /// <para>The identifier of the data unit summary table to which the metric belongs. For the segment-level summary table, see UnitSummaryId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>800</para>
            /// </summary>
            [NameInMap("DomainSummaryId")]
            [Validation(Required=false)]
            public long? DomainSummaryId { get; set; }

            /// <summary>
            /// <para>The name of the data unit summary logical table associated with the metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dws_all</para>
            /// </summary>
            [NameInMap("DomainSummaryName")]
            [Validation(Required=false)]
            public string DomainSummaryName { get; set; }

            /// <summary>
            /// <para>The identifier of the associated development task when expert coding is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>910</para>
            /// </summary>
            [NameInMap("FileId")]
            [Validation(Required=false)]
            public string FileId { get; set; }

            /// <summary>
            /// <para>The name of the development task associated with the metric when expert coding is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>payment_daily</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The name of the owner of the associated development task when expert coding is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("FileOwnerName")]
            [Validation(Required=false)]
            public string FileOwnerName { get; set; }

            /// <summary>
            /// <para>The time when the record was first created. The format is yyyy-MM-dd HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-18 10:00:00</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The time when the record was last updated. The format is yyyy-MM-dd HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-18 10:15:00</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public string GmtModified { get; set; }

            /// <summary>
            /// <para>The Chinese name of the statistical granularity, which describes the business granularity represented by each aggregation result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>买家</para>
            /// </summary>
            [NameInMap("GranularityCn")]
            [Validation(Required=false)]
            public string GranularityCn { get; set; }

            /// <summary>
            /// <para>The ID of the statistical granularity, which identifies the dimensions by which the metric is aggregated. When filtering by granularity, convert this value to a string and pass it to the DerivedIndexFilterCriteria.GranularityId array.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223551</para>
            /// </summary>
            [NameInMap("GranularityId")]
            [Validation(Required=false)]
            public long? GranularityId { get; set; }

            /// <summary>
            /// <para>Indicates whether a production version is available. A value of true indicates that a corresponding record exists in the production environment. This does not mean that the latest modification has been published.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("HasProd")]
            [Validation(Required=false)]
            public bool? HasProd { get; set; }

            /// <summary>
            /// <para>The object ID used to query the details of a derived metric. Pass this value to the Id parameter of GetDerivedIndex.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223556</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The user ID of the user who last modified this record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("LastModifier")]
            [Validation(Required=false)]
            public string LastModifier { get; set; }

            /// <summary>
            /// <para>The display name of the last modifier for this record. Use LastModifier to identify the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("LastModifierName")]
            [Validation(Required=false)]
            public string LastModifierName { get; set; }

            /// <summary>
            /// <para>The data retention period in days.</para>
            /// 
            /// <b>Example:</b>
            /// <para>365</para>
            /// </summary>
            [NameInMap("LifeCycle")]
            [Validation(Required=false)]
            public int? LifeCycle { get; set; }

            /// <summary>
            /// <para>The calculation definition of the metric. For auto-coded metrics, this is interpreted in combination with the parent atomic metric, business filter, granularity, and statistical period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT COUNT(rpc_amount) FROM fct_c21c3ac0af</para>
            /// </summary>
            [NameInMap("Logic")]
            [Validation(Required=false)]
            public string Logic { get; set; }

            /// <summary>
            /// <para>Indicates whether a calculation expression is configured. For auto-coded metrics, view the statistical criteria in combination with the parent atomic metric and path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("LogicSwitch")]
            [Validation(Required=false)]
            public bool? LogicSwitch { get; set; }

            /// <summary>
            /// <para>The English name of the derived metric. To display the Chinese name, read the Cn field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0ad</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The naming method. Valid values: 0: Generated based on naming conventions. 1: Custom name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("NamingMethod")]
            [Validation(Required=false)]
            public int? NamingMethod { get; set; }

            /// <summary>
            /// <para>Indicates whether the current changes need to be published. A value of true indicates that the changes still require publishing. For dual-environment projects, you must separately complete production publishing after a successful submission.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("NeedPublish")]
            [Validation(Required=false)]
            public bool? NeedPublish { get; set; }

            /// <summary>
            /// <para>The user ID of the O&amp;M owner responsible for daily operations and maintenance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10004</para>
            /// </summary>
            [NameInMap("OpsOwner")]
            [Validation(Required=false)]
            public string OpsOwner { get; set; }

            /// <summary>
            /// <para>The display name of the O&amp;M owner for this record. Use OpsOwner to identify the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("OpsOwnerName")]
            [Validation(Required=false)]
            public string OpsOwnerName { get; set; }

            /// <summary>
            /// <para>The user ID of the current owner. This may differ from the creator after personnel changes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("Owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The display name of the owner for this record. Use Owner to identify the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("OwnerName")]
            [Validation(Required=false)]
            public string OwnerName { get; set; }

            /// <summary>
            /// <para>The parent atomic metric and its associated business filters and dimension paths. If multiple parent items exist, also check ParentAtomicIndexes.</para>
            /// </summary>
            [NameInMap("ParentAtomicIndex")]
            [Validation(Required=false)]
            public GetDerivedIndexVersionResponseBodyDataParentAtomicIndex ParentAtomicIndex { get; set; }
            public class GetDerivedIndexVersionResponseBodyDataParentAtomicIndex : TeaModel {
                /// <summary>
                /// <para>The atomic metric that serves as the calculation basis for the derived metric. Use this value to call GetAtomicIndex.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223528</para>
                /// </summary>
                [NameInMap("AtomicIndexId")]
                [Validation(Required=false)]
                public long? AtomicIndexId { get; set; }

                /// <summary>
                /// <para>The business filter associated with the current logic. Pass this value to the Id parameter of GetBizCondition when querying business filters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223535</para>
                /// </summary>
                [NameInMap("BizConditionId")]
                [Validation(Required=false)]
                public long? BizConditionId { get; set; }

                /// <summary>
                /// <para>The statistical paths from the current parent metric to each dimension. Roles are required to distinguish references only when the same dimension appears multiple times in the granularity.</para>
                /// </summary>
                [NameInMap("DimPaths")]
                [Validation(Required=false)]
                public List<GetDerivedIndexVersionResponseBodyDataParentAtomicIndexDimPaths> DimPaths { get; set; }
                public class GetDerivedIndexVersionResponseBodyDataParentAtomicIndexDimPaths : TeaModel {
                    /// <summary>
                    /// <para>The display name of the destination dimension for the current statistical path.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>买家维度</para>
                    /// </summary>
                    [NameInMap("DimCn")]
                    [Validation(Required=false)]
                    public string DimCn { get; set; }

                    /// <summary>
                    /// <para>The identifier of the dimension table associated with the path. Use this value as the ModelId parameter when calling GetDimTable.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("DimId")]
                    [Validation(Required=false)]
                    public long? DimId { get; set; }

                    /// <summary>
                    /// <para>The name of the dimension to which the current statistical path points.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dim_c21c3ac0an</para>
                    /// </summary>
                    [NameInMap("DimName")]
                    [Validation(Required=false)]
                    public string DimName { get; set; }

                    /// <summary>
                    /// <para>The path from the source table to the destination dimension. When creating a metric, use the actual available paths returned by GetDerivedIndexOptions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>fct_c21c3ac0af.dim_c21c3ac0an</para>
                    /// </summary>
                    [NameInMap("Path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                    /// <summary>
                    /// <para>The role used to distinguish multiple references to the same dimension within the same granularity. This parameter is required when the same dimension is referenced multiple times. Leave it empty in other scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>buyer</para>
                    /// </summary>
                    [NameInMap("RoleForIndex")]
                    [Validation(Required=false)]
                    public string RoleForIndex { get; set; }

                }

            }

            /// <summary>
            /// <para>Multiple parent atomic metrics and their respective associated business filters and dimension paths. Read them separately by parent item to avoid mixing business filters from different sources.</para>
            /// </summary>
            [NameInMap("ParentAtomicIndexes")]
            [Validation(Required=false)]
            public List<GetDerivedIndexVersionResponseBodyDataParentAtomicIndexes> ParentAtomicIndexes { get; set; }
            public class GetDerivedIndexVersionResponseBodyDataParentAtomicIndexes : TeaModel {
                /// <summary>
                /// <para>The atomic metric that serves as the calculation basis for the derived metric. Use this value to call GetAtomicIndex.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223528</para>
                /// </summary>
                [NameInMap("AtomicIndexId")]
                [Validation(Required=false)]
                public long? AtomicIndexId { get; set; }

                /// <summary>
                /// <para>The business filter associated with the current logic. Pass this value to the Id parameter of GetBizCondition when querying business filters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223535</para>
                /// </summary>
                [NameInMap("BizConditionId")]
                [Validation(Required=false)]
                public long? BizConditionId { get; set; }

                /// <summary>
                /// <para>The statistical paths from the current parent metric to each dimension. Roles are required to distinguish references only when the same dimension appears multiple times in the granularity.</para>
                /// </summary>
                [NameInMap("DimPaths")]
                [Validation(Required=false)]
                public List<GetDerivedIndexVersionResponseBodyDataParentAtomicIndexesDimPaths> DimPaths { get; set; }
                public class GetDerivedIndexVersionResponseBodyDataParentAtomicIndexesDimPaths : TeaModel {
                    /// <summary>
                    /// <para>The display name of the destination dimension for the current statistical path.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>买家维度</para>
                    /// </summary>
                    [NameInMap("DimCn")]
                    [Validation(Required=false)]
                    public string DimCn { get; set; }

                    /// <summary>
                    /// <para>The identifier of the dimension table associated with the path. Use this value as the ModelId parameter when calling GetDimTable.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("DimId")]
                    [Validation(Required=false)]
                    public long? DimId { get; set; }

                    /// <summary>
                    /// <para>The name of the dimension to which the current statistical path points.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dim_c21c3ac0an</para>
                    /// </summary>
                    [NameInMap("DimName")]
                    [Validation(Required=false)]
                    public string DimName { get; set; }

                    /// <summary>
                    /// <para>The path from the source table to the destination dimension. When creating a metric, use the actual available paths returned by GetDerivedIndexOptions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>fct_c21c3ac0af.dim_c21c3ac0an</para>
                    /// </summary>
                    [NameInMap("Path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                    /// <summary>
                    /// <para>The role used to distinguish multiple references to the same dimension within the same granularity. This parameter is required when the same dimension is referenced multiple times. Leave it empty in other scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>buyer</para>
                    /// </summary>
                    [NameInMap("RoleForIndex")]
                    [Validation(Required=false)]
                    public string RoleForIndex { get; set; }

                }

            }

            /// <summary>
            /// <para>The logical partitions and their physical column mapping information. You can use this to verify the partition format and the existence of the corresponding columns.</para>
            /// </summary>
            [NameInMap("Partitions")]
            [Validation(Required=false)]
            public List<GetDerivedIndexVersionResponseBodyDataPartitions> Partitions { get; set; }
            public class GetDerivedIndexVersionResponseBodyDataPartitions : TeaModel {
                /// <summary>
                /// <para>The identifier of the partition field in the corresponding materialized field or aggregate table attribute.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223398</para>
                /// </summary>
                [NameInMap("AttributeId")]
                [Validation(Required=false)]
                public long? AttributeId { get; set; }

                /// <summary>
                /// <para>The display name that describes the meaning of the logical partition field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>业务日期</para>
                /// </summary>
                [NameInMap("PartitionCn")]
                [Validation(Required=false)]
                public string PartitionCn { get; set; }

                /// <summary>
                /// <para>The data type of the partition column in the corresponding physical table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>STRING</para>
                /// </summary>
                [NameInMap("PartitionColumnDataType")]
                [Validation(Required=false)]
                public string PartitionColumnDataType { get; set; }

                /// <summary>
                /// <para>The description of the partition column recorded in the physical table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Statistical date</para>
                /// </summary>
                [NameInMap("PartitionColumnDesc")]
                [Validation(Required=false)]
                public string PartitionColumnDesc { get; set; }

                /// <summary>
                /// <para>The column name used when the logical partition is mapped to the physical table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ds</para>
                /// </summary>
                [NameInMap("PartitionColumnName")]
                [Validation(Required=false)]
                public string PartitionColumnName { get; set; }

                /// <summary>
                /// <para>The data type of the logical partition field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>STRING</para>
                /// </summary>
                [NameInMap("PartitionDataType")]
                [Validation(Required=false)]
                public string PartitionDataType { get; set; }

                /// <summary>
                /// <para>The format used to generate or parse partition values, such as yyyyMMdd for daily partitions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>yyyyMMdd</para>
                /// </summary>
                [NameInMap("PartitionFormat")]
                [Validation(Required=false)]
                public string PartitionFormat { get; set; }

                /// <summary>
                /// <para>The name that identifies the partition in the logical model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ds</para>
                /// </summary>
                [NameInMap("PartitionName")]
                [Validation(Required=false)]
                public string PartitionName { get; set; }

                /// <summary>
                /// <para>Applies only to time partitions. Valid values: 1: Daily partition. 2: Hourly partition. 3: Minute partition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PartitionType")]
                [Validation(Required=false)]
                public int? PartitionType { get; set; }

                /// <summary>
                /// <para>This field may be returned for externally registered metrics. Indicates whether the mapped column exists in the corresponding physical table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("PhysicalColumnExist")]
                [Validation(Required=false)]
                public bool? PhysicalColumnExist { get; set; }

            }

            /// <summary>
            /// <para>The configured statistical paths and dimension roles used to view how metrics are associated with statistical granularities. Call GetDerivedIndexOptions to retrieve available paths before creation.</para>
            /// </summary>
            [NameInMap("PathList")]
            [Validation(Required=false)]
            public List<GetDerivedIndexVersionResponseBodyDataPathList> PathList { get; set; }
            public class GetDerivedIndexVersionResponseBodyDataPathList : TeaModel {
                /// <summary>
                /// <para>The identifier of the associated atomic metric, which can be passed to the Id parameter of GetAtomicIndex.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223528</para>
                /// </summary>
                [NameInMap("AtomIndexId")]
                [Validation(Required=false)]
                public long? AtomIndexId { get; set; }

                /// <summary>
                /// <para>The display name of the business object associated with the path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>客户</para>
                /// </summary>
                [NameInMap("BizObjectCn")]
                [Validation(Required=false)]
                public string BizObjectCn { get; set; }

                /// <summary>
                /// <para>The English name of the business object associated with the path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>customer</para>
                /// </summary>
                [NameInMap("BizObjectName")]
                [Validation(Required=false)]
                public string BizObjectName { get; set; }

                /// <summary>
                /// <para>The user ID of the business owner responsible for the business definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10002</para>
                /// </summary>
                [NameInMap("BizOwner")]
                [Validation(Required=false)]
                public string BizOwner { get; set; }

                /// <summary>
                /// <para>The Chinese name used to display the statistical path in the user interface. For the corresponding English name, see Name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>支付到客户</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The user ID of the data owner responsible for data management.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10003</para>
                /// </summary>
                [NameInMap("DataOwner")]
                [Validation(Required=false)]
                public string DataOwner { get; set; }

                /// <summary>
                /// <para>The identifier of the derived metric to which the path belongs, which can be used as the Id parameter for GetDerivedIndex.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223556</para>
                /// </summary>
                [NameInMap("DerivedIndexId")]
                [Validation(Required=false)]
                public long? DerivedIndexId { get; set; }

                /// <summary>
                /// <para>Records the business meaning or usage instructions of the statistical path. This field can be empty if not specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Payment to customer description</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The identifier of the associated dimension, which can be used to locate the corresponding dimension table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223396</para>
                /// </summary>
                [NameInMap("DimensionId")]
                [Validation(Required=false)]
                public long? DimensionId { get; set; }

                /// <summary>
                /// <para>The time when the record was first created. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The time when the record was last updated. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>The unique identifier of the statistical path within its scope.</para>
                /// 
                /// <b>Example:</b>
                /// <para>621</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The user ID of the user who last modified this record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The name of the current statistical path, including the source and the traversed dimensions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fct_c21c3ac0af.dim_c21c3ac0an</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The user ID of the O&amp;M owner responsible for daily operations and maintenance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The user ID of the current owner. This may differ from the creator after personnel changes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The Chinese name used to display the business role played by the dimension in the path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>买家</para>
                /// </summary>
                [NameInMap("RoleCn")]
                [Validation(Required=false)]
                public string RoleCn { get; set; }

                /// <summary>
                /// <para>Identifies the purpose of the dimension in this relationship, such as buyer or seller.</para>
                /// 
                /// <b>Example:</b>
                /// <para>buyer</para>
                /// </summary>
                [NameInMap("RoleName")]
                [Validation(Required=false)]
                public string RoleName { get; set; }

                /// <summary>
                /// <para>The development status. Valid values: 0: Draft. 1: Submitting. 2: Submitted. 100: In development. A submitted item in the development environment must still be published separately to the production environment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                /// <summary>
                /// <para>The ID of the tenant to which this record belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

            }

            /// <summary>
            /// <para>The calculation period type. Valid values: 1: Day. 2: Hour. 3: Minute. Select the corresponding calculation logic based on the period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PeriodType")]
            [Validation(Required=false)]
            public int? PeriodType { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. The name of the physical table in the catalog. For the specific table identifier, see PhysicalTableGuid.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dws_all</para>
            /// </summary>
            [NameInMap("PhysicalCatalogTableName")]
            [Validation(Required=false)]
            public string PhysicalCatalogTableName { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. The data type of the corresponding physical column, which can be used to verify the metric result mapping.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BIGINT</para>
            /// </summary>
            [NameInMap("PhysicalColumnDataType")]
            [Validation(Required=false)]
            public string PhysicalColumnDataType { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. The metadata remark of the corresponding physical column.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Payment amount in the last day</para>
            /// </summary>
            [NameInMap("PhysicalColumnDesc")]
            [Validation(Required=false)]
            public string PhysicalColumnDesc { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. Indicates whether the mapped column exists in the corresponding physical table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("PhysicalColumnExist")]
            [Validation(Required=false)]
            public bool? PhysicalColumnExist { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. The name of the column in the physical table that corresponds to the metric result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pay_amount_1d</para>
            /// </summary>
            [NameInMap("PhysicalColumnName")]
            [Validation(Required=false)]
            public string PhysicalColumnName { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. The metadata remark of the associated physical table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Payment summary</para>
            /// </summary>
            [NameInMap("PhysicalTableDesc")]
            [Validation(Required=false)]
            public string PhysicalTableDesc { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. Indicates whether the associated physical table exists, which does not mean that the table already contains data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("PhysicalTableExist")]
            [Validation(Required=false)]
            public bool? PhysicalTableExist { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. Used to identify the associated physical table in the metadata. The actual format depends on the computing engine.</para>
            /// 
            /// <b>Example:</b>
            /// <para>odps_project_dev.dws_all</para>
            /// </summary>
            [NameInMap("PhysicalTableGuid")]
            [Validation(Required=false)]
            public string PhysicalTableGuid { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. The data retention period in days for the corresponding physical table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>365</para>
            /// </summary>
            [NameInMap("PhysicalTableLifeCycle")]
            [Validation(Required=false)]
            public int? PhysicalTableLifeCycle { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. The name of the physical table to which the metric results are written or mapped.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dws_all</para>
            /// </summary>
            [NameInMap("PhysicalTableName")]
            [Validation(Required=false)]
            public string PhysicalTableName { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. The identifier of the scheduling node that produces the physical table. This field can be empty if no associated node exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>911</para>
            /// </summary>
            [NameInMap("PhysicalTableNodeId")]
            [Validation(Required=false)]
            public string PhysicalTableNodeId { get; set; }

            /// <summary>
            /// <para>This field may be returned for externally registered metrics. The display name of the current owner of the corresponding physical table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("PhysicalTableOwnerName")]
            [Validation(Required=false)]
            public string PhysicalTableOwnerName { get; set; }

            /// <summary>
            /// <para>The update frequency of the associated physical table. This field may be returned for externally registered metrics.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DAY</para>
            /// </summary>
            [NameInMap("PhysicalTableUpdateFrequency")]
            [Validation(Required=false)]
            public string PhysicalTableUpdateFrequency { get; set; }

            /// <summary>
            /// <para>The project to which the derived metric belongs. When querying details, use the Id value as ProjectId and ensure the query environment remains consistent.</para>
            /// </summary>
            [NameInMap("Project")]
            [Validation(Required=false)]
            public GetDerivedIndexVersionResponseBodyDataProject Project { get; set; }
            public class GetDerivedIndexVersionResponseBodyDataProject : TeaModel {
                /// <summary>
                /// <para>The user ID of the business owner responsible for the business definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10002</para>
                /// </summary>
                [NameInMap("BizOwner")]
                [Validation(Required=false)]
                public string BizOwner { get; set; }

                /// <summary>
                /// <para>The display name of the business owner for this record. Use BizOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("BizOwnerName")]
                [Validation(Required=false)]
                public string BizOwnerName { get; set; }

                /// <summary>
                /// <para>The Chinese name of the business unit used for display purposes. Use BizUnitId for queries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>交易</para>
                /// </summary>
                [NameInMap("BizUnitCn")]
                [Validation(Required=false)]
                public string BizUnitCn { get; set; }

                /// <summary>
                /// <para>The ID of the business unit to which the record belongs. You can use this ID to limit the scope of list queries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>The English name of the business unit to which the object belongs. This may differ from the project name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>trade</para>
                /// </summary>
                [NameInMap("BizUnitName")]
                [Validation(Required=false)]
                public string BizUnitName { get; set; }

                /// <summary>
                /// <para>The Chinese name of the project used for display in the console. For the corresponding English name, refer to Name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>开发项目</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The user ID of the data owner responsible for data management.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10003</para>
                /// </summary>
                [NameInMap("DataOwner")]
                [Validation(Required=false)]
                public string DataOwner { get; set; }

                /// <summary>
                /// <para>The display name of the data owner for this record. Use DataOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("DataOwnerName")]
                [Validation(Required=false)]
                public string DataOwnerName { get; set; }

                /// <summary>
                /// <para>The identifier of the data source used by the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3010</para>
                /// </summary>
                [NameInMap("DataSourceId")]
                [Validation(Required=false)]
                public long? DataSourceId { get; set; }

                /// <summary>
                /// <para>The name of the data source associated with the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_dev</para>
                /// </summary>
                [NameInMap("DataSourceName")]
                [Validation(Required=false)]
                public string DataSourceName { get; set; }

                /// <summary>
                /// <para>The business meaning or usage instructions of the project. This field can be empty if not specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Development project description</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The project environment. Valid values: DEV: Development environment. PROD: Production environment or basic project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DEV</para>
                /// </summary>
                [NameInMap("Env")]
                [Validation(Required=false)]
                public string Env { get; set; }

                /// <summary>
                /// <para>The time when the record was first created. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The time when the record was last updated. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>The ID of the project to which the derived metric belongs. Pass this value to ProjectId when calling GetDerivedIndex.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7308813864180736</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>Specifies whether the project is a shared computing project. A value of true indicates that the current project uses the shared computing project configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsShareComputerProject")]
                [Validation(Required=false)]
                public bool? IsShareComputerProject { get; set; }

                /// <summary>
                /// <para>The user ID of the user who last modified this record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The display name of the last modifier for this record. Use LastModifier to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>The project mode. A value of BASIC indicates a basic project. A value of DEV_PROD indicates a project with isolated development and production environments.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DEV_PROD</para>
                /// </summary>
                [NameInMap("ModeEnum")]
                [Validation(Required=false)]
                public string ModeEnum { get; set; }

                /// <summary>
                /// <para>The English name of the project. To display the Chinese name, refer to Cn.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_project_dev</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The tag used to identify the namespace of the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dev</para>
                /// </summary>
                [NameInMap("NameSpaceTag")]
                [Validation(Required=false)]
                public string NameSpaceTag { get; set; }

                /// <summary>
                /// <para>The user ID of the O&amp;M owner responsible for daily operations and maintenance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The display name of the O&amp;M owner for this record. Use OpsOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The user ID of the current owner. This may differ from the creator after personnel changes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The display name of the owner for this record. Use Owner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the tenant to which this record belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

            }

            /// <summary>
            /// <para>The servitization status. Valid values: 0: Not servitized. 1: Servitization succeeded. 2: Servitization failed. This status is independent of the submit status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ServitizationStatus")]
            [Validation(Required=false)]
            public int? ServitizationStatus { get; set; }

            /// <summary>
            /// <para>The mapping of source metrics referenced for calculation. Read the associated string value by key. This field may be empty if no mapping is recorded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("SourceMetrics")]
            [Validation(Required=false)]
            public Dictionary<string, object> SourceMetrics { get; set; }

            /// <summary>
            /// <para>The statistical period used by the metric, including the period identifier, window boundary, and period type.</para>
            /// </summary>
            [NameInMap("StatPeriod")]
            [Validation(Required=false)]
            public GetDerivedIndexVersionResponseBodyDataStatPeriod StatPeriod { get; set; }
            public class GetDerivedIndexVersionResponseBodyDataStatPeriod : TeaModel {
                /// <summary>
                /// <para>The abbreviation used to identify the statistical window, such as 1d for the last day. Use the period Id for filtering.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1d</para>
                /// </summary>
                [NameInMap("Abbreviation")]
                [Validation(Required=false)]
                public string Abbreviation { get; set; }

                /// <summary>
                /// <para>The user ID of the business owner responsible for the business definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10002</para>
                /// </summary>
                [NameInMap("BizOwner")]
                [Validation(Required=false)]
                public string BizOwner { get; set; }

                /// <summary>
                /// <para>The display name of the business owner for this record. Use BizOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("BizOwnerName")]
                [Validation(Required=false)]
                public string BizOwnerName { get; set; }

                /// <summary>
                /// <para>The Chinese name of the statistical period used for display in the console. For the corresponding English name, refer to Name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>最近1天</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The user ID of the data owner responsible for data management.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10003</para>
                /// </summary>
                [NameInMap("DataOwner")]
                [Validation(Required=false)]
                public string DataOwner { get; set; }

                /// <summary>
                /// <para>The display name of the data owner for this record. Use DataOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("DataOwnerName")]
                [Validation(Required=false)]
                public string DataOwnerName { get; set; }

                /// <summary>
                /// <para>The business meaning or usage instructions of the statistical period. This field can be empty if not specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Description of the last 1 day</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The end time of the specified time range, in the yyyy-MM-dd HH:mm:ss format. If an expression is used, refer to PeriodEnd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 23:59:59</para>
                /// </summary>
                [NameInMap("EndTime")]
                [Validation(Required=false)]
                public string EndTime { get; set; }

                /// <summary>
                /// <para>The time when the record was first created. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The time when the record was last updated. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>The identifier of the statistical period. When filtering by statistical period, convert this value to a string and place it in the StatPeriod array.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120023</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The user ID of the user who last modified this record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The display name of the last modifier for this record. Use LastModifier to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>Specifies whether a period expression is configured. If the value is true, view the calculation expression of the time window through PeriodStart and PeriodEnd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("LogicSwitch")]
                [Validation(Required=false)]
                public bool? LogicSwitch { get; set; }

                /// <summary>
                /// <para>The English name of the statistical period. To display the Chinese name, read the Cn field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1d</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The user ID of the O&amp;M owner responsible for daily operations and maintenance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The display name of the O&amp;M owner for this record. Use OpsOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The user ID of the current owner. This may differ from the creator after personnel changes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The display name of the owner for this record. Use Owner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The end configuration of the statistical window relative to the baseline period. Read this value based on the original period definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>&quot;${bizdate}&quot;</para>
                /// </summary>
                [NameInMap("PeriodEnd")]
                [Validation(Required=false)]
                public string PeriodEnd { get; set; }

                /// <summary>
                /// <para>The start configuration of the statistical window relative to the baseline period. Read this value based on the original period definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>&quot;${bizdate}&quot;</para>
                /// </summary>
                [NameInMap("PeriodStart")]
                [Validation(Required=false)]
                public string PeriodStart { get; set; }

                /// <summary>
                /// <para>The calculation period type. Valid values: 1: Day. 2: Hour. 3: Minute. Select the corresponding calculation logic based on the period.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PeriodType")]
                [Validation(Required=false)]
                public int? PeriodType { get; set; }

                /// <summary>
                /// <para>The start time of the specified time range, in the yyyy-MM-dd HH:mm:ss format. If an expression is used, refer to PeriodStart.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 00:00:00</para>
                /// </summary>
                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public string StartTime { get; set; }

                /// <summary>
                /// <para>The ID of the tenant to which this record belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

            }

            /// <summary>
            /// <para>The development status. Valid values: 0: Draft. 1: Submitting. 2: Submitted. 100: In development. A submitted item in the development environment must still be published separately to the production environment.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The ID of the tenant to which this record belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("TenantId")]
            [Validation(Required=false)]
            public long? TenantId { get; set; }

            /// <summary>
            /// <para>The identifier of the measurement unit configured for the metric. This field may be empty if no unit is configured.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8010</para>
            /// </summary>
            [NameInMap("UnitId")]
            [Validation(Required=false)]
            public long? UnitId { get; set; }

            /// <summary>
            /// <para>The display unit used for the result value. This field may be empty if no unit is configured.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CNY</para>
            /// </summary>
            [NameInMap("UnitName")]
            [Validation(Required=false)]
            public string UnitName { get; set; }

            /// <summary>
            /// <para>The identifier of the summary table for the business unit to which the metric belongs. You can verify this value against the table IDs in the summary table list of the same business unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223553</para>
            /// </summary>
            [NameInMap("UnitSummaryId")]
            [Validation(Required=false)]
            public long? UnitSummaryId { get; set; }

            /// <summary>
            /// <para>The name of the summary logical table for the business unit where the metric resides. This name can be used to identify the associated summary table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dws_c21c3ac0aon</para>
            /// </summary>
            [NameInMap("UnitSummaryName")]
            [Validation(Required=false)]
            public string UnitSummaryName { get; set; }

            /// <summary>
            /// <para>The current modeling creation process uses 0 by default. For the specific unit, refer to UnitId and UnitName.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("UnitType")]
            [Validation(Required=false)]
            public long? UnitType { get; set; }

            /// <summary>
            /// <para>The version record selected for this query. Version is the submitted version number, and ModelId is the ID of the modeling object.</para>
            /// </summary>
            [NameInMap("VersionDTO")]
            [Validation(Required=false)]
            public GetDerivedIndexVersionResponseBodyDataVersionDTO VersionDTO { get; set; }
            public class GetDerivedIndexVersionResponseBodyDataVersionDTO : TeaModel {
                /// <summary>
                /// <para>The change description provided when this version was submitted.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Supplement payment definition</para>
                /// </summary>
                [NameInMap("Comment")]
                [Validation(Required=false)]
                public string Comment { get; set; }

                /// <summary>
                /// <para>Indicates whether this version has a publish record. You still need to specify the version number to view the version content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("ExistPublished")]
                [Validation(Required=false)]
                public bool? ExistPublished { get; set; }

                /// <summary>
                /// <para>The time when the record was first created. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The time when the record was last updated. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>The identifier of the version record. Use ModelId and Version when querying version details.</para>
                /// 
                /// <b>Example:</b>
                /// <para>902</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The identifier of the modeling object corresponding to the current version. Pass this value as Id when querying the details of this version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223556</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>The value is DERIVED_INDEX, which indicates that this version belongs to a derived metric.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DERIVED_INDEX</para>
                /// </summary>
                [NameInMap("OneDataType")]
                [Validation(Required=false)]
                public string OneDataType { get; set; }

                /// <summary>
                /// <para>The ID of the tenant to which this record belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

                /// <summary>
                /// <para>The identifier of the user who generated this version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("UserId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

                /// <summary>
                /// <para>The display name of the user who generated this version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("UserName")]
                [Validation(Required=false)]
                public string UserName { get; set; }

                /// <summary>
                /// <para>After selecting this version, pass the field value as a string to the ModelVersion parameter of the corresponding version details API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

        }

        /// <summary>
        /// <para>The HTTP status code returned by the backend.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
