// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class IntelligenceListShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The customer logon name. Exact match is supported. The system first queries the corresponding UID based on the logon name and then filters the list based on the UID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tradesecond</para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>The account relation type filter. Valid values: 1 (Cloud relation) and 2 (MaaS relation).</para>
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
        /// <para>XXXX Co., Ltd</para>
        /// </summary>
        [NameInMap("CustomerName")]
        [Validation(Required=false)]
        public string CustomerName { get; set; }

        /// <summary>
        /// <para>The account name of the follow-up employee. Exact match is supported. Returns customers directly followed up by this employee and that the caller has permission to view.</para>
        /// 
        /// <b>Example:</b>
        /// <para>abc</para>
        /// </summary>
        [NameInMap("EmployeeAccountName")]
        [Validation(Required=false)]
        public string EmployeeAccountName { get; set; }

        /// <summary>
        /// <para>The maximum follow-up duration in business days. This parameter takes effect only for groups that are being followed up. Only groups with a follow-up duration less than or equal to this value are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("FollowDaysMax")]
        [Validation(Required=false)]
        public int? FollowDaysMax { get; set; }

        /// <summary>
        /// <para>The minimum follow-up duration in business days. This parameter takes effect only for groups that are being followed up. Only groups with a follow-up duration greater than or equal to this value are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("FollowDaysMin")]
        [Validation(Required=false)]
        public int? FollowDaysMin { get; set; }

        /// <summary>
        /// <para>The end time of the group creation time range. The value is inclusive. Format: yyyy-MM-dd.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-01</para>
        /// </summary>
        [NameInMap("GmtCreateEnd")]
        [Validation(Required=false)]
        public string GmtCreateEnd { get; set; }

        /// <summary>
        /// <para>The start time of the group creation time range. The value is inclusive. Format: yyyy-MM-dd.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-01</para>
        /// </summary>
        [NameInMap("GmtCreateStart")]
        [Validation(Required=false)]
        public string GmtCreateStart { get; set; }

        /// <summary>
        /// <para>The intelligence name. Fuzzy match is supported. If any intelligence name in a group matches, the group is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Customers with insufficient MaaS-Qoder seats - Enterprise</para>
        /// </summary>
        [NameInMap("IntelligenceName")]
        [Validation(Required=false)]
        public string IntelligenceName { get; set; }

        /// <summary>
        /// <para>The group status filter. Multiple values are supported and evaluated as a union. Valid values: 1 (Unprocessed), 2 (Following up), 3 (No intention), 4 (Interested), and 5 (Invalid).</para>
        /// 
        /// <b>Example:</b>
        /// <para>[1,2]</para>
        /// </summary>
        [NameInMap("IntelligenceStatusList")]
        [Validation(Required=false)]
        public string IntelligenceStatusListShrink { get; set; }

        /// <summary>
        /// <para>The sort direction. This parameter takes effect only when OrderField is set to followDays. Valid value: asc (ascending order of follow-up duration, with the shortest duration first).</para>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("OrderDirection")]
        [Validation(Required=false)]
        public string OrderDirection { get; set; }

        /// <summary>
        /// <para>The sort field. Default value: latest (descending order of the latest intelligence time). You can also sort by follow-up duration by setting this parameter to followDays.</para>
        /// 
        /// <b>Example:</b>
        /// <para>followDays</para>
        /// </summary>
        [NameInMap("OrderField")]
        [Validation(Required=false)]
        public string OrderField { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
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
