// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class GetAtomicIndexResponseBody : TeaModel {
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
        /// <para>The atomic metric details.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetAtomicIndexResponseBodyData Data { get; set; }
        public class GetAtomicIndexResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The approval ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("ApprovalProcessId")]
            [Validation(Required=false)]
            public long? ApprovalProcessId { get; set; }

            /// <summary>
            /// <para>The approval status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INIT</para>
            /// </summary>
            [NameInMap("ApprovalStatus")]
            [Validation(Required=false)]
            public string ApprovalStatus { get; set; }

            /// <summary>
            /// <para>The calculation logic of the atomic metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("AtomIndexLogic")]
            [Validation(Required=false)]
            public string AtomIndexLogic { get; set; }

            /// <summary>
            /// <para>The atomic metric type. Valid values: PROTO (atomic metric) and DERIVED (derived atomic metric).</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROTO</para>
            /// </summary>
            [NameInMap("AtomIndexType")]
            [Validation(Required=false)]
            public string AtomIndexType { get; set; }

            /// <summary>
            /// <para>The list of calculation logics for each period of the atomic metric.</para>
            /// </summary>
            [NameInMap("AtomicIndexLogics")]
            [Validation(Required=false)]
            public List<GetAtomicIndexResponseBodyDataAtomicIndexLogics> AtomicIndexLogics { get; set; }
            public class GetAtomicIndexResponseBodyDataAtomicIndexLogics : TeaModel {
                /// <summary>
                /// <para>The ID of the associated atomic metric.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123</para>
                /// </summary>
                [NameInMap("AtomIndexId")]
                [Validation(Required=false)]
                public long? AtomIndexId { get; set; }

                /// <summary>
                /// <para>The calculation logic of the atomic metric.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("AtomIndexLogic")]
                [Validation(Required=false)]
                public string AtomIndexLogic { get; set; }

                /// <summary>
                /// <para>The calculation logic of the atomic metric represented by the business unit and name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("AtomIndexLogicByBizUnitAndName")]
                [Validation(Required=false)]
                public string AtomIndexLogicByBizUnitAndName { get; set; }

                /// <summary>
                /// <para>The calculation logic of the atomic metric represented by the name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("AtomIndexLogicByName")]
                [Validation(Required=false)]
                public string AtomIndexLogicByName { get; set; }

                /// <summary>
                /// <para>The name of the time column for the business process.</para>
                /// 
                /// <b>Example:</b>
                /// <para>col01</para>
                /// </summary>
                [NameInMap("BizProcessTimeColumnName")]
                [Validation(Required=false)]
                public string BizProcessTimeColumnName { get; set; }

                /// <summary>
                /// <para>The ID of the calculation logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12791683</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>Specifies whether the calculation logic is accumulative.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsAccSum")]
                [Validation(Required=false)]
                public bool? IsAccSum { get; set; }

                /// <summary>
                /// <para>The list of source IDs for the calculation logic.</para>
                /// </summary>
                [NameInMap("LogicSourceIds")]
                [Validation(Required=false)]
                public List<long?> LogicSourceIds { get; set; }

                /// <summary>
                /// <para>The ID of the source model for the calculation logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1978</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>The name of the source model for the calculation logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tf-testacc-name82671</para>
                /// </summary>
                [NameInMap("ModelName")]
                [Validation(Required=false)]
                public string ModelName { get; set; }

                /// <summary>
                /// <para>The ID of the project to which the source model of the calculation logic belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2928938</para>
                /// </summary>
                [NameInMap("ModelProjectId")]
                [Validation(Required=false)]
                public long? ModelProjectId { get; set; }

                /// <summary>
                /// <para>The type of the source model for the calculation logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>55</para>
                /// </summary>
                [NameInMap("ModelType")]
                [Validation(Required=false)]
                public string ModelType { get; set; }

                /// <summary>
                /// <para>The list of parent atomic metric IDs.</para>
                /// </summary>
                [NameInMap("ParentAtomicIndexIds")]
                [Validation(Required=false)]
                public List<long?> ParentAtomicIndexIds { get; set; }

                /// <summary>
                /// <para>The code of the period type corresponding to the calculation logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PeriodType")]
                [Validation(Required=false)]
                public int? PeriodType { get; set; }

                /// <summary>
                /// <para>The source attribute path of the calculation logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fct_c21c3ac0af.dim_c21c3ac0an.c21c3ac0aon_id</para>
                /// </summary>
                [NameInMap("SourcePathAttribute")]
                [Validation(Required=false)]
                public string SourcePathAttribute { get; set; }

                /// <summary>
                /// <para>The ID of the time column for the calculation logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>302</para>
                /// </summary>
                [NameInMap("TimeColumn")]
                [Validation(Required=false)]
                public long? TimeColumn { get; set; }

                /// <summary>
                /// <para>The name of the time column for the calculation logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pay_time</para>
                /// </summary>
                [NameInMap("TimeColumnName")]
                [Validation(Required=false)]
                public string TimeColumnName { get; set; }

                /// <summary>
                /// <para>The format of the time column for the calculation logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>yyyyMMdd</para>
                /// </summary>
                [NameInMap("TimeFormat")]
                [Validation(Required=false)]
                public string TimeFormat { get; set; }

                /// <summary>
                /// <para>The list of attributes used by the calculation logic.</para>
                /// </summary>
                [NameInMap("UsedAttributes")]
                [Validation(Required=false)]
                public List<string> UsedAttributes { get; set; }

                /// <summary>
                /// <para>The list of fields used by the calculation logic.</para>
                /// </summary>
                [NameInMap("UsedFields")]
                [Validation(Required=false)]
                public List<string> UsedFields { get; set; }

            }

            /// <summary>
            /// <para>The business entity to which the atomic metric belongs.</para>
            /// </summary>
            [NameInMap("BizEntity")]
            [Validation(Required=false)]
            public GetAtomicIndexResponseBodyDataBizEntity BizEntity { get; set; }
            public class GetAtomicIndexResponseBodyDataBizEntity : TeaModel {
                /// <summary>
                /// <para>The approval process ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>901</para>
                /// </summary>
                [NameInMap("ApprovalProcessId")]
                [Validation(Required=false)]
                public string ApprovalProcessId { get; set; }

                /// <summary>
                /// <para>The approval status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>INIT</para>
                /// </summary>
                [NameInMap("ApprovalStatus")]
                [Validation(Required=false)]
                public string ApprovalStatus { get; set; }

                /// <summary>
                /// <para>The identifier of the business owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10002</para>
                /// </summary>
                [NameInMap("BizOwner")]
                [Validation(Required=false)]
                public string BizOwner { get; set; }

                /// <summary>
                /// <para>The name of the business owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("BizOwnerName")]
                [Validation(Required=false)]
                public string BizOwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the associated business unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>The Chinese name of the business entity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>支付事件</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The ID of the data domain to which the business entity belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>214510</para>
                /// </summary>
                [NameInMap("DataDomainId")]
                [Validation(Required=false)]
                public long? DataDomainId { get; set; }

                /// <summary>
                /// <para>The identifier of the data owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10003</para>
                /// </summary>
                [NameInMap("DataOwner")]
                [Validation(Required=false)]
                public string DataOwner { get; set; }

                /// <summary>
                /// <para>The name of the data owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("DataOwnerName")]
                [Validation(Required=false)]
                public string DataOwnerName { get; set; }

                /// <summary>
                /// <para>The description of the business entity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Payment event description</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The creation time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The last modification time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>The ID of the business entity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223386</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The identifier of the last modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The name of the last modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>The name of the business entity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aof</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The online status of the business entity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PUBLISHED</para>
                /// </summary>
                [NameInMap("OnlineStatus")]
                [Validation(Required=false)]
                public string OnlineStatus { get; set; }

                /// <summary>
                /// <para>The identifier of the O&amp;M owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The name of the O&amp;M owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The identifier of the owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The name of the owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The status code of the business entity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>201</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                /// <summary>
                /// <para>The subdivided type of the business entity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIZ_EVENT</para>
                /// </summary>
                [NameInMap("SubdividedType")]
                [Validation(Required=false)]
                public string SubdividedType { get; set; }

                /// <summary>
                /// <para>The ID of the tenant.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

                /// <summary>
                /// <para>The type of the business entity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIZ_PROCESS</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The ID of the associated business entity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223386</para>
            /// </summary>
            [NameInMap("BizEntityId")]
            [Validation(Required=false)]
            public long? BizEntityId { get; set; }

            /// <summary>
            /// <para>The identifier of the business owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10002</para>
            /// </summary>
            [NameInMap("BizOwner")]
            [Validation(Required=false)]
            public string BizOwner { get; set; }

            /// <summary>
            /// <para>The name of the business owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("BizOwnerName")]
            [Validation(Required=false)]
            public string BizOwnerName { get; set; }

            /// <summary>
            /// <para>The Chinese name of the associated business unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>交易</para>
            /// </summary>
            [NameInMap("BizUnitCn")]
            [Validation(Required=false)]
            public string BizUnitCn { get; set; }

            /// <summary>
            /// <para>The ID of the associated business unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7306990012783552</para>
            /// </summary>
            [NameInMap("BizUnitId")]
            [Validation(Required=false)]
            public long? BizUnitId { get; set; }

            /// <summary>
            /// <para>The name of the associated business unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>trade</para>
            /// </summary>
            [NameInMap("BizUnitName")]
            [Validation(Required=false)]
            public string BizUnitName { get; set; }

            /// <summary>
            /// <para>The Chinese name of the atomic metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>支付笔数</para>
            /// </summary>
            [NameInMap("Cn")]
            [Validation(Required=false)]
            public string Cn { get; set; }

            /// <summary>
            /// <para>The data domain to which the atomic metric belongs.</para>
            /// </summary>
            [NameInMap("DataDomain")]
            [Validation(Required=false)]
            public GetAtomicIndexResponseBodyDataDataDomain DataDomain { get; set; }
            public class GetAtomicIndexResponseBodyDataDataDomain : TeaModel {
                /// <summary>
                /// <para>The abbreviation of the data domain.</para>
                /// 
                /// <b>Example:</b>
                /// <para>trd</para>
                /// </summary>
                [NameInMap("Abbreviation")]
                [Validation(Required=false)]
                public string Abbreviation { get; set; }

                /// <summary>
                /// <para>The identifier of the business owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10002</para>
                /// </summary>
                [NameInMap("BizOwner")]
                [Validation(Required=false)]
                public string BizOwner { get; set; }

                /// <summary>
                /// <para>The name of the business owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("BizOwnerName")]
                [Validation(Required=false)]
                public string BizOwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the associated business unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>The Chinese name of the data domain.</para>
                /// 
                /// <b>Example:</b>
                /// <para>交易</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The identifier of the data owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10003</para>
                /// </summary>
                [NameInMap("DataOwner")]
                [Validation(Required=false)]
                public string DataOwner { get; set; }

                /// <summary>
                /// <para>The name of the data owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("DataOwnerName")]
                [Validation(Required=false)]
                public string DataOwnerName { get; set; }

                /// <summary>
                /// <para>The description of the data domain.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Transaction description</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The full Chinese name of the data domain.</para>
                /// 
                /// <b>Example:</b>
                /// <para>交易/支付</para>
                /// </summary>
                [NameInMap("FullCn")]
                [Validation(Required=false)]
                public string FullCn { get; set; }

                /// <summary>
                /// <para>The full name of the data domain.</para>
                /// 
                /// <b>Example:</b>
                /// <para>trade/payment</para>
                /// </summary>
                [NameInMap("FullName")]
                [Validation(Required=false)]
                public string FullName { get; set; }

                /// <summary>
                /// <para>The creation time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The last modification time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>The data domain ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>214510</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The identifier of the last modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The name of the last modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>The name of the data endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0a</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The identifier of the O&amp;M owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The name of the O&amp;M owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The identifier of the owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The name of the owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the parent data domain.</para>
                /// 
                /// <b>Example:</b>
                /// <para>102</para>
                /// </summary>
                [NameInMap("ParentDataDomainId")]
                [Validation(Required=false)]
                public long? ParentDataDomainId { get; set; }

                /// <summary>
                /// <para>The ID of the tenant.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

            }

            /// <summary>
            /// <para>The identifier of the data owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10003</para>
            /// </summary>
            [NameInMap("DataOwner")]
            [Validation(Required=false)]
            public string DataOwner { get; set; }

            /// <summary>
            /// <para>The name of the data owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("DataOwnerName")]
            [Validation(Required=false)]
            public string DataOwnerName { get; set; }

            /// <summary>
            /// <para>The data type of the atomic metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BIGINT</para>
            /// </summary>
            [NameInMap("DataType")]
            [Validation(Required=false)]
            public string DataType { get; set; }

            /// <summary>
            /// <para>The description of the atomic metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Description of payment count</para>
            /// </summary>
            [NameInMap("Des")]
            [Validation(Required=false)]
            public string Des { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-18 10:00:00</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The last modification time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-18 10:15:00</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public string GmtModified { get; set; }

            /// <summary>
            /// <para>The ID of the atomic metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223528</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>Specifies whether the atomic metric is accumulative.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsAccSum")]
            [Validation(Required=false)]
            public bool? IsAccSum { get; set; }

            /// <summary>
            /// <para>The identifier of the last modifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("LastModifier")]
            [Validation(Required=false)]
            public string LastModifier { get; set; }

            /// <summary>
            /// <para>The name of the last modifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("LastModifierName")]
            [Validation(Required=false)]
            public string LastModifierName { get; set; }

            /// <summary>
            /// <para>The compute logic switch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("LogicSwitch")]
            [Validation(Required=false)]
            public bool? LogicSwitch { get; set; }

            /// <summary>
            /// <para>The ID of the source model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223390</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public long? ModelId { get; set; }

            /// <summary>
            /// <para>The type of the source model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DWD</para>
            /// </summary>
            [NameInMap("ModelType")]
            [Validation(Required=false)]
            public string ModelType { get; set; }

            /// <summary>
            /// <para>The name of the atomic metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0aa</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The identifier of the O&amp;M owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10004</para>
            /// </summary>
            [NameInMap("OpsOwner")]
            [Validation(Required=false)]
            public string OpsOwner { get; set; }

            /// <summary>
            /// <para>The name of the O&amp;M owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("OpsOwnerName")]
            [Validation(Required=false)]
            public string OpsOwnerName { get; set; }

            /// <summary>
            /// <para>The identifier of the owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("Owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The name of the owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("OwnerName")]
            [Validation(Required=false)]
            public string OwnerName { get; set; }

            /// <summary>
            /// <para>The list of parent atomic metric IDs.</para>
            /// </summary>
            [NameInMap("ParentIds")]
            [Validation(Required=false)]
            public List<long?> ParentIds { get; set; }

            /// <summary>
            /// <para>The list of period type codes for the atomic metric.</para>
            /// </summary>
            [NameInMap("PeriodTypes")]
            [Validation(Required=false)]
            public List<int?> PeriodTypes { get; set; }

            /// <summary>
            /// <para>The Chinese name of the associated project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Transaction development project</para>
            /// </summary>
            [NameInMap("ProjectCn")]
            [Validation(Required=false)]
            public string ProjectCn { get; set; }

            /// <summary>
            /// <para>The ID of the associated project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7308813864180736</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

            /// <summary>
            /// <para>The name of the associated project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>odps_project</para>
            /// </summary>
            [NameInMap("ProjectName")]
            [Validation(Required=false)]
            public string ProjectName { get; set; }

            /// <summary>
            /// <para>The ID of the project to which the source model belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7308813864180736</para>
            /// </summary>
            [NameInMap("SourceModelProjectId")]
            [Validation(Required=false)]
            public long? SourceModelProjectId { get; set; }

            /// <summary>
            /// <para>The source attribute path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fct_c21c3ac0af.dim_c21c3ac0an.c21c3ac0aon_id</para>
            /// </summary>
            [NameInMap("SourcePathAttribute")]
            [Validation(Required=false)]
            public string SourcePathAttribute { get; set; }

            /// <summary>
            /// <para>The status code of the atomic metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The ID of the tenant.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("TenantId")]
            [Validation(Required=false)]
            public long? TenantId { get; set; }

            /// <summary>
            /// <para>The attribute ID of the time column.</para>
            /// 
            /// <b>Example:</b>
            /// <para>302</para>
            /// </summary>
            [NameInMap("TimeColAttributeId")]
            [Validation(Required=false)]
            public long? TimeColAttributeId { get; set; }

            /// <summary>
            /// <para>The format of the time column.</para>
            /// 
            /// <b>Example:</b>
            /// <para>yyyyMMdd</para>
            /// </summary>
            [NameInMap("TimeColFormat")]
            [Validation(Required=false)]
            public string TimeColFormat { get; set; }

            /// <summary>
            /// <para>The ID of the measurement unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8010</para>
            /// </summary>
            [NameInMap("UnitId")]
            [Validation(Required=false)]
            public long? UnitId { get; set; }

            /// <summary>
            /// <para>The name of the measurement unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Yuan</para>
            /// </summary>
            [NameInMap("UnitName")]
            [Validation(Required=false)]
            public string UnitName { get; set; }

            /// <summary>
            /// <para>The measurement unit type code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("UnitType")]
            [Validation(Required=false)]
            public long? UnitType { get; set; }

            /// <summary>
            /// <para>The list of attributes used by the atomic metric.</para>
            /// </summary>
            [NameInMap("UsedAttributes")]
            [Validation(Required=false)]
            public List<string> UsedAttributes { get; set; }

            /// <summary>
            /// <para>The list of fields used by the atomic metric.</para>
            /// </summary>
            [NameInMap("UsedFields")]
            [Validation(Required=false)]
            public List<string> UsedFields { get; set; }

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
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
