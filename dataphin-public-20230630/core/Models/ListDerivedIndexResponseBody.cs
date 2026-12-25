// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListDerivedIndexResponseBody : TeaModel {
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
        /// <para>The paginated results of derived metrics. The record list is in Data.Data, and the total count is in Data.TotalCount.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListDerivedIndexResponseBodyData Data { get; set; }
        public class ListDerivedIndexResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The derived metric records on the current page. The Id of each item can be used to query details. The last page may contain fewer records than the PageSize.</para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<ListDerivedIndexResponseBodyDataData> Data { get; set; }
            public class ListDerivedIndexResponseBodyDataData : TeaModel {
                /// <summary>
                /// <para>The user identifier of the business owner responsible for the business definition.</para>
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
                public List<ListDerivedIndexResponseBodyDataDataCatalogDTOS> CatalogDTOS { get; set; }
                public class ListDerivedIndexResponseBodyDataDataCatalogDTOS : TeaModel {
                    /// <summary>
                    /// <para>The user identifier of the business owner responsible for the business definition.</para>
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
                    /// <para>The identifier of the business unit to which the record belongs. It can be used to limit the scope of list queries.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7306990012783552</para>
                    /// </summary>
                    [NameInMap("BizUnitId")]
                    [Validation(Required=false)]
                    public long? BizUnitId { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the metric catalog displayed in the console. For the English name, refer to Name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>支付</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the data owner responsible for data management.</para>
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
                    /// <para>The user identifier of the user who last modified this record.</para>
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
                    /// <para>The user identifier of the O&amp;M owner responsible for daily operations and maintenance.</para>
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
                    /// <para>The user identifier of the current owner. This may differ from the creator after personnel changes.</para>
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
                    /// <para>The identifier of the tenant to which this record belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The Chinese name of the derived metric displayed in the console. For the English name, refer to Name.</para>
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
                /// <para>The compute type. Valid values: 1: Automatic encoding. 2: Expert encoding. 3: External table registration. 4: Dedicated for derived metrics. The registration type may be returned when querying history records.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ComputeType")]
                [Validation(Required=false)]
                public int? ComputeType { get; set; }

                /// <summary>
                /// <para>Indicates whether the metric is materialized. If the value is true, the metric is materialized as a field. To check whether a corresponding version exists in the production environment, refer to HasProd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("ConstructionFlag")]
                [Validation(Required=false)]
                public bool? ConstructionFlag { get; set; }

                /// <summary>
                /// <para>The data domain information, including the current level identifier, name, and parent data domain identifier. It can be used to locate the business ownership.</para>
                /// </summary>
                [NameInMap("DataDomain")]
                [Validation(Required=false)]
                public ListDerivedIndexResponseBodyDataDataDataDomain DataDomain { get; set; }
                public class ListDerivedIndexResponseBodyDataDataDataDomain : TeaModel {
                    /// <summary>
                    /// <para>The English abbreviation of the data domain configuration. It can be used to identify the data domain part in the naming.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>trd</para>
                    /// </summary>
                    [NameInMap("Abbreviation")]
                    [Validation(Required=false)]
                    public string Abbreviation { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the business owner responsible for the business definition.</para>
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
                    /// <para>The identifier of the business unit to which the record belongs. It can be used to limit the scope of list queries.</para>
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
                    /// <para>The user identifier of the data owner responsible for data management.</para>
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
                    /// <para>The description of the data domain, which records its business meaning or usage instructions. This field can be left empty.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Transaction description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The full Chinese path of the data domain, including the names of its parent data domains.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>交易/支付</para>
                    /// </summary>
                    [NameInMap("FullCn")]
                    [Validation(Required=false)]
                    public string FullCn { get; set; }

                    /// <summary>
                    /// <para>The full English path of the data domain, including the names of its parent data domains.</para>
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
                    /// <para>The user identifier of the user who last modified this record.</para>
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
                    /// <para>The English name of the data domain. To display the Chinese name, use the Cn field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0a</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the O&amp;M owner responsible for daily operations and maintenance.</para>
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
                    /// <para>The user identifier of the current owner. This may differ from the creator after personnel changes.</para>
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
                    /// <para>The ID of the direct parent data domain when building the data domain hierarchy. Top-level data domains may not have a parent.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>102</para>
                    /// </summary>
                    [NameInMap("ParentDataDomainId")]
                    [Validation(Required=false)]
                    public long? ParentDataDomainId { get; set; }

                    /// <summary>
                    /// <para>The identifier of the tenant to which this record belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The ID of the data domain to which the item belongs. This is used separately from the business segment ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>214510</para>
                /// </summary>
                [NameInMap("DataDomainId")]
                [Validation(Required=false)]
                public long? DataDomainId { get; set; }

                /// <summary>
                /// <para>The user identifier of the data owner responsible for data management.</para>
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
                /// <para>The data type of the calculation result, such as BIGINT, DOUBLE, or STRING. The specific type is determined by the metric definition and the computing engine.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIGINT</para>
                /// </summary>
                [NameInMap("DataType")]
                [Validation(Required=false)]
                public string DataType { get; set; }

                /// <summary>
                /// <para>The description of the derived metric, which records its business meaning or usage instructions. This field can be left empty.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Description of payment count in the last day</para>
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
                /// <para>The scheduling frequency. Valid values: 1: Monthly. 2: Weekly. 3: Daily. 4: Hourly. 5: Minutely. The frequency and statistical period are configured separately.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("DispatchFrequency")]
                [Validation(Required=false)]
                public int? DispatchFrequency { get; set; }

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
                /// <para>The Chinese name of the statistical granularity, which describes the business granularity represented by each aggregated result.</para>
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
                /// <para>Indicates whether a production version exists. A value of true indicates that a corresponding record exists in the production environment. This does not necessarily mean that the latest modification has been published.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("HasProd")]
                [Validation(Required=false)]
                public bool? HasProd { get; set; }

                /// <summary>
                /// <para>The object ID used to query the details of the derived metric. Pass this value to the Id parameter of GetDerivedIndex.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223556</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The user identifier of the user who last modified this record.</para>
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
                /// <para>The data retention period, in days.</para>
                /// 
                /// <b>Example:</b>
                /// <para>365</para>
                /// </summary>
                [NameInMap("LifeCycle")]
                [Validation(Required=false)]
                public int? LifeCycle { get; set; }

                /// <summary>
                /// <para>Derived from the calculation definition of the metric. During automatic coding, it is interpreted in combination with the parent atomic metric, business condition, granularity, and statistical period.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT COUNT(rpc_amount) FROM fct_c21c3ac0af</para>
                /// </summary>
                [NameInMap("Logic")]
                [Validation(Required=false)]
                public string Logic { get; set; }

                /// <summary>
                /// <para>Indicates whether a calculation expression is configured. For automatically coded metrics, the statistical scope can be viewed in combination with the parent atomic metric and path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("LogicSwitch")]
                [Validation(Required=false)]
                public bool? LogicSwitch { get; set; }

                /// <summary>
                /// <para>The English name of the derived metric. Read the Cn field to display the Chinese name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0ad</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: Generated based on naming conventions.</description></item>
                /// <item><description>1: Custom name.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("NamingMethod")]
                [Validation(Required=false)]
                public int? NamingMethod { get; set; }

                /// <summary>
                /// <para>A value of true indicates that the current change still needs to be published. For dual-environment projects, production publishing must be completed separately after a successful submission.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("NeedPublish")]
                [Validation(Required=false)]
                public bool? NeedPublish { get; set; }

                /// <summary>
                /// <para>The user identifier of the O&amp;M owner responsible for daily operations and maintenance.</para>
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
                /// <para>The user identifier of the current owner. This may differ from the creator after personnel changes.</para>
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
                /// <para>The parent atomic metric and its associated business conditions and dimension paths. If multiple parent items exist, also check ParentAtomicIndexes.</para>
                /// </summary>
                [NameInMap("ParentAtomicIndex")]
                [Validation(Required=false)]
                public ListDerivedIndexResponseBodyDataDataParentAtomicIndex ParentAtomicIndex { get; set; }
                public class ListDerivedIndexResponseBodyDataDataParentAtomicIndex : TeaModel {
                    /// <summary>
                    /// <para>The atomic metric that serves as the calculation basis for the derived metric. You can use this value to query GetAtomicIndex.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223528</para>
                    /// </summary>
                    [NameInMap("AtomicIndexId")]
                    [Validation(Required=false)]
                    public long? AtomicIndexId { get; set; }

                    /// <summary>
                    /// <para>The business condition associated with the current logic. It is passed as the Id to GetBizCondition when querying business conditions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223535</para>
                    /// </summary>
                    [NameInMap("BizConditionId")]
                    [Validation(Required=false)]
                    public long? BizConditionId { get; set; }

                    /// <summary>
                    /// <para>The statistical paths from the current parent metric to each dimension. Roles are required for differentiation only when the same dimension appears multiple times in the granularity.</para>
                    /// </summary>
                    [NameInMap("DimPaths")]
                    [Validation(Required=false)]
                    public List<ListDerivedIndexResponseBodyDataDataParentAtomicIndexDimPaths> DimPaths { get; set; }
                    public class ListDerivedIndexResponseBodyDataDataParentAtomicIndexDimPaths : TeaModel {
                        /// <summary>
                        /// <para>The display name of the destination dimension for the current statistical path.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Buyer dimension</para>
                        /// </summary>
                        [NameInMap("DimCn")]
                        [Validation(Required=false)]
                        public string DimCn { get; set; }

                        /// <summary>
                        /// <para>The identifier of the dimension table associated with the path. It is used as the ModelId when querying GetDimTable.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>223396</para>
                        /// </summary>
                        [NameInMap("DimId")]
                        [Validation(Required=false)]
                        public long? DimId { get; set; }

                        /// <summary>
                        /// <para>The name of the dimension pointed to by the current statistical path.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>dim_c21c3ac0an</para>
                        /// </summary>
                        [NameInMap("DimName")]
                        [Validation(Required=false)]
                        public string DimName { get; set; }

                        /// <summary>
                        /// <para>The path from the source table to the destination dimension. When creating, use the actual available paths returned by GetDerivedIndexOptions.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>fct_c21c3ac0af.dim_c21c3ac0an</para>
                        /// </summary>
                        [NameInMap("Path")]
                        [Validation(Required=false)]
                        public string Path { get; set; }

                        /// <summary>
                        /// <para>Differentiates each reference when the same dimension is repeatedly referenced within the same granularity. It must be specified in this case. It is usually left empty in other scenarios.</para>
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
                /// <para>Multiple parent atomic metrics and their respective associated business conditions and dimension paths. Read them separately by parent item to avoid mixing business conditions from different sources.</para>
                /// </summary>
                [NameInMap("ParentAtomicIndexes")]
                [Validation(Required=false)]
                public List<ListDerivedIndexResponseBodyDataDataParentAtomicIndexes> ParentAtomicIndexes { get; set; }
                public class ListDerivedIndexResponseBodyDataDataParentAtomicIndexes : TeaModel {
                    /// <summary>
                    /// <para>The atomic metric that serves as the calculation basis for the derived metric. You can use this value to query GetAtomicIndex.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223528</para>
                    /// </summary>
                    [NameInMap("AtomicIndexId")]
                    [Validation(Required=false)]
                    public long? AtomicIndexId { get; set; }

                    /// <summary>
                    /// <para>The business condition associated with the current logic. It is passed as the Id to GetBizCondition when querying business conditions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223535</para>
                    /// </summary>
                    [NameInMap("BizConditionId")]
                    [Validation(Required=false)]
                    public long? BizConditionId { get; set; }

                    /// <summary>
                    /// <para>The statistical paths from the current parent metric to each dimension. Roles are required for differentiation only when the same dimension appears multiple times in the granularity.</para>
                    /// </summary>
                    [NameInMap("DimPaths")]
                    [Validation(Required=false)]
                    public List<ListDerivedIndexResponseBodyDataDataParentAtomicIndexesDimPaths> DimPaths { get; set; }
                    public class ListDerivedIndexResponseBodyDataDataParentAtomicIndexesDimPaths : TeaModel {
                        /// <summary>
                        /// <para>The display name of the destination dimension for the current statistical path.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Buyer dimension</para>
                        /// </summary>
                        [NameInMap("DimCn")]
                        [Validation(Required=false)]
                        public string DimCn { get; set; }

                        /// <summary>
                        /// <para>The identifier of the dimension table associated with the path. It is used as the ModelId when querying GetDimTable.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>223396</para>
                        /// </summary>
                        [NameInMap("DimId")]
                        [Validation(Required=false)]
                        public long? DimId { get; set; }

                        /// <summary>
                        /// <para>The name of the dimension pointed to by the current statistical path.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>dim_c21c3ac0an</para>
                        /// </summary>
                        [NameInMap("DimName")]
                        [Validation(Required=false)]
                        public string DimName { get; set; }

                        /// <summary>
                        /// <para>The path from the source table to the destination dimension. When creating, use the actual available paths returned by GetDerivedIndexOptions.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>fct_c21c3ac0af.dim_c21c3ac0an</para>
                        /// </summary>
                        [NameInMap("Path")]
                        [Validation(Required=false)]
                        public string Path { get; set; }

                        /// <summary>
                        /// <para>Differentiates each reference when the same dimension is repeatedly referenced within the same granularity. It must be specified in this case. It is usually left empty in other scenarios.</para>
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
                /// <para>The logical partitions and their physical column mapping information. You can verify the partition format and whether the corresponding columns exist.</para>
                /// </summary>
                [NameInMap("Partitions")]
                [Validation(Required=false)]
                public List<ListDerivedIndexResponseBodyDataDataPartitions> Partitions { get; set; }
                public class ListDerivedIndexResponseBodyDataDataPartitions : TeaModel {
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
                    /// <para>The meaning of the logical partition field for display purposes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Business date</para>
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
                    /// <para>The remark of the partition column recorded in the physical table.</para>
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
                    /// <para>Applicable only to time partitions. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>1: Daily partition.</description></item>
                    /// <item><description>2: Hourly partition.</description></item>
                    /// <item><description>3: Minute partition.</description></item>
                    /// </list>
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
                public List<ListDerivedIndexResponseBodyDataDataPathList> PathList { get; set; }
                public class ListDerivedIndexResponseBodyDataDataPathList : TeaModel {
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
                    /// <para>The user identifier of the business owner responsible for the business definition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10002</para>
                    /// </summary>
                    [NameInMap("BizOwner")]
                    [Validation(Required=false)]
                    public string BizOwner { get; set; }

                    /// <summary>
                    /// <para>The Chinese name used to display the statistical path in the user interface. For the corresponding English name, refer to Name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>支付到客户</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the data owner responsible for data management.</para>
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
                    /// <para>The user identifier of the user who last modified this record.</para>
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
                    /// <para>The user identifier of the O&amp;M owner responsible for daily operations and maintenance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10004</para>
                    /// </summary>
                    [NameInMap("OpsOwner")]
                    [Validation(Required=false)]
                    public string OpsOwner { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the current owner. This may differ from the creator after personnel changes.</para>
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
                    /// <para>The development status. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>0: Draft.</description></item>
                    /// <item><description>1: Submitting.</description></item>
                    /// <item><description>2: Submitted.</description></item>
                    /// <item><description>100: Developing.
                    /// A metric submitted in the development environment must still be published separately to the production environment.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public int? Status { get; set; }

                    /// <summary>
                    /// <para>The identifier of the tenant to which this record belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The calculation period type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Day.</description></item>
                /// <item><description>2: Hour.</description></item>
                /// <item><description>3: Minute.
                /// Select the corresponding calculation logic based on the period.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PeriodType")]
                [Validation(Required=false)]
                public int? PeriodType { get; set; }

                /// <summary>
                /// <para>This field may be returned for externally registered metrics. The name of the physical table in the catalog. For the specific table identifier, refer to PhysicalTableGuid.</para>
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
                /// <para>This field may be returned for externally registered metrics. The metadata description of the corresponding physical column.</para>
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
                /// <para>This field may be returned for externally registered metrics. The metadata description of the associated physical table.</para>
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
                /// <para>This field may be returned for externally registered metrics. Indicates the update frequency of the associated physical table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DAY</para>
                /// </summary>
                [NameInMap("PhysicalTableUpdateFrequency")]
                [Validation(Required=false)]
                public string PhysicalTableUpdateFrequency { get; set; }

                /// <summary>
                /// <para>The project to which the derived metric belongs. When querying details, use the Id here as ProjectId and ensure the query environment remains consistent.</para>
                /// </summary>
                [NameInMap("Project")]
                [Validation(Required=false)]
                public ListDerivedIndexResponseBodyDataDataProject Project { get; set; }
                public class ListDerivedIndexResponseBodyDataDataProject : TeaModel {
                    /// <summary>
                    /// <para>The user identifier of the business owner responsible for the business definition.</para>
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
                    /// <para>The Chinese name of the business unit, which is used for display purposes. Use BizUnitId for queries.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>交易</para>
                    /// </summary>
                    [NameInMap("BizUnitCn")]
                    [Validation(Required=false)]
                    public string BizUnitCn { get; set; }

                    /// <summary>
                    /// <para>The identifier of the business unit to which the record belongs. It can be used to limit the scope of list queries.</para>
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
                    /// <para>The Chinese name of the project, which is used for display in the console. For the English name, see Name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>开发项目</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the data owner responsible for data management.</para>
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
                    /// <para>The ID of the data source used by the project.</para>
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
                    /// <para>The description of the project, which records the business meaning or usage instructions. This field can be empty if not specified.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Development project description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The project environment. A value of DEV indicates a development environment, and a value of PROD indicates a production environment or a basic project.</para>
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
                    /// <para>The ID of the project to which the derived metric belongs. Pass this value to ProjectId when you call GetDerivedIndex.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7308813864180736</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the current project uses the shared computing project configuration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsShareComputerProject")]
                    [Validation(Required=false)]
                    public bool? IsShareComputerProject { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the user who last modified this record.</para>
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
                    /// <para>The project mode. A value of BASIC indicates a basic project, and a value of DEV_PROD indicates a project with isolated development and production environments.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DEV_PROD</para>
                    /// </summary>
                    [NameInMap("ModeEnum")]
                    [Validation(Required=false)]
                    public string ModeEnum { get; set; }

                    /// <summary>
                    /// <para>The English name of the project. To display the Chinese name, read the Cn field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>odps_project_dev</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The namespace tag used to distinguish the namespace used by the project.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dev</para>
                    /// </summary>
                    [NameInMap("NameSpaceTag")]
                    [Validation(Required=false)]
                    public string NameSpaceTag { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the O&amp;M owner responsible for daily operations and maintenance.</para>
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
                    /// <para>The user identifier of the current owner. This may differ from the creator after personnel changes.</para>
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
                    /// <para>The identifier of the tenant to which this record belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The servitization status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: Not servitized.</description></item>
                /// <item><description>1: Servitization succeeded.</description></item>
                /// <item><description>2: Servitization failed.
                /// This status is independent of the development submit status.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ServitizationStatus")]
                [Validation(Required=false)]
                public int? ServitizationStatus { get; set; }

                /// <summary>
                /// <para>The mapping of source metrics referenced for calculation. Read the associated string value by key. This field may be empty if no mapping is recorded.</para>
                /// </summary>
                [NameInMap("SourceMetrics")]
                [Validation(Required=false)]
                public Dictionary<string, string> SourceMetrics { get; set; }

                /// <summary>
                /// <para>The statistical period used by the metric, including the period ID, window boundaries, and period type.</para>
                /// </summary>
                [NameInMap("StatPeriod")]
                [Validation(Required=false)]
                public ListDerivedIndexResponseBodyDataDataStatPeriod StatPeriod { get; set; }
                public class ListDerivedIndexResponseBodyDataDataStatPeriod : TeaModel {
                    /// <summary>
                    /// <para>The abbreviation used to identify the statistical window, such as 1d for the last day. Use the period ID for filtering.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1d</para>
                    /// </summary>
                    [NameInMap("Abbreviation")]
                    [Validation(Required=false)]
                    public string Abbreviation { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the business owner responsible for the business definition.</para>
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
                    /// <para>The Chinese name of the statistical period, which is used for display in the console. For the English name, see Name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>最近1天</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the data owner responsible for data management.</para>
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
                    /// <para>The end time of the specified time range, in the yyyy-MM-dd HH:mm:ss format. To use an expression, see PeriodEnd.</para>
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
                    /// <para>The identifier of the statistical period. When you filter by statistical period, convert this value to a string and add it to the StatPeriod array.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>120023</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the user who last modified this record.</para>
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
                    /// <para>Specifies whether a period expression is configured. If the value is true, view the calculation expression of the time window by using PeriodStart and PeriodEnd.</para>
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
                    /// <para>The user identifier of the O&amp;M owner responsible for daily operations and maintenance.</para>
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
                    /// <para>The user identifier of the current owner. This may differ from the creator after personnel changes.</para>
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
                    /// <para>The end configuration of the statistical window relative to the baseline period. This value is read based on the original period definition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>&quot;${bizdate}&quot;</para>
                    /// </summary>
                    [NameInMap("PeriodEnd")]
                    [Validation(Required=false)]
                    public string PeriodEnd { get; set; }

                    /// <summary>
                    /// <para>The start configuration of the statistical window relative to the baseline period. This value is read based on the original period definition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>&quot;${bizdate}&quot;</para>
                    /// </summary>
                    [NameInMap("PeriodStart")]
                    [Validation(Required=false)]
                    public string PeriodStart { get; set; }

                    /// <summary>
                    /// <para>The calculation period type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>1: Day.</description></item>
                    /// <item><description>2: Hour.</description></item>
                    /// <item><description>3: Minute.
                    /// Select the corresponding calculation logic based on the period.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PeriodType")]
                    [Validation(Required=false)]
                    public int? PeriodType { get; set; }

                    /// <summary>
                    /// <para>The start time of the specified time range, in the yyyy-MM-dd HH:mm:ss format. To use an expression, see PeriodStart.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 00:00:00</para>
                    /// </summary>
                    [NameInMap("StartTime")]
                    [Validation(Required=false)]
                    public string StartTime { get; set; }

                    /// <summary>
                    /// <para>The identifier of the tenant to which this record belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The development status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: Draft.</description></item>
                /// <item><description>1: Submitting.</description></item>
                /// <item><description>2: Submitted.</description></item>
                /// <item><description>100: Developing.
                /// A metric submitted in the development environment must still be published separately to the production environment.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                /// <summary>
                /// <para>The identifier of the tenant to which this record belongs.</para>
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
                /// <para>The display unit used for result values. This field may be empty if no unit is configured.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CNY</para>
                /// </summary>
                [NameInMap("UnitName")]
                [Validation(Required=false)]
                public string UnitName { get; set; }

                /// <summary>
                /// <para>The identifier of the aggregate table for the business unit to which the metric belongs. You can verify this value against the table IDs in the aggregate table list of the same business unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223553</para>
                /// </summary>
                [NameInMap("UnitSummaryId")]
                [Validation(Required=false)]
                public long? UnitSummaryId { get; set; }

                /// <summary>
                /// <para>The name of the aggregate logical table for the business unit where the metric resides. You can use this name to identify the associated aggregate table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dws_c21c3ac0aon</para>
                /// </summary>
                [NameInMap("UnitSummaryName")]
                [Validation(Required=false)]
                public string UnitSummaryName { get; set; }

                /// <summary>
                /// <para>The default value for the current modeling creation process is 0. For the specific unit, see UnitId and UnitName.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("UnitType")]
                [Validation(Required=false)]
                public long? UnitType { get; set; }

            }

            /// <summary>
            /// <para>The total number of records that meet the specified conditions. If DoNotCount is set to true, do not use this value to determine the last page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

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
