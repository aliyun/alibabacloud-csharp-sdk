// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class LeadsListRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the assigned employee. Only exact match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>234322</para>
        /// </summary>
        [NameInMap("AssignedEmpId")]
        [Validation(Required=false)]
        public string AssignedEmpId { get; set; }

        /// <summary>
        /// <para>The account association type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Cloud lead</description></item>
        /// <item><description>2: MaaS lead</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("BusinessRelationType")]
        [Validation(Required=false)]
        public int? BusinessRelationType { get; set; }

        /// <summary>
        /// <para>The customer name. Fuzzy match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>XXXX有限公司</para>
        /// </summary>
        [NameInMap("CustomerName")]
        [Validation(Required=false)]
        public string CustomerName { get; set; }

        /// <summary>
        /// <para>The end of the creation time range. The value is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796731012000</para>
        /// </summary>
        [NameInMap("GmtCreateEnd")]
        [Validation(Required=false)]
        public long? GmtCreateEnd { get; set; }

        /// <summary>
        /// <para>The start of the creation time range. The value is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796731012000</para>
        /// </summary>
        [NameInMap("GmtCreateStart")]
        [Validation(Required=false)]
        public long? GmtCreateStart { get; set; }

        /// <summary>
        /// <para>The end of the protection period expiration time range. The value is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796731012000</para>
        /// </summary>
        [NameInMap("GmtProtectionEndEnd")]
        [Validation(Required=false)]
        public long? GmtProtectionEndEnd { get; set; }

        /// <summary>
        /// <para>The start of the protection period expiration time range. The value is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796731012000</para>
        /// </summary>
        [NameInMap("GmtProtectionEndStart")]
        [Validation(Required=false)]
        public long? GmtProtectionEndStart { get; set; }

        /// <summary>
        /// <para>The lead name. Fuzzy match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MaaS-近30天在百炼有较多调用次数-企业</para>
        /// </summary>
        [NameInMap("LeadsName")]
        [Validation(Required=false)]
        public string LeadsName { get; set; }

        /// <summary>
        /// <para>The lead status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Pending</description></item>
        /// <item><description>2: Following up</description></item>
        /// <item><description>3: Not interested</description></item>
        /// <item><description>4: Interested</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("LeadsStatus")]
        [Validation(Required=false)]
        public int? LeadsStatus { get; set; }

        /// <summary>
        /// <para>The lead tag. Only exact match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Maas</para>
        /// </summary>
        [NameInMap("LeadsTag")]
        [Validation(Required=false)]
        public string LeadsTag { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values: ASC and DESC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DESC</para>
        /// </summary>
        [NameInMap("OrderDirection")]
        [Validation(Required=false)]
        public string OrderDirection { get; set; }

        /// <summary>
        /// <para>The field used for sorting. Supported fields: gmtCreate, gmtProtectionEnd, and gmtLastOperate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GmtCreate</para>
        /// </summary>
        [NameInMap("OrderField")]
        [Validation(Required=false)]
        public string OrderField { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public int? PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 20.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

    }

}
