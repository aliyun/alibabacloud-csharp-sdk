// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class OutboundQueryRecordListRequest : TeaModel {
        /// <summary>
        /// <para>The call status filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Waiting for answer.</description></item>
        /// <item><description>2: Connecting.</description></item>
        /// <item><description>3: Call completed.</description></item>
        /// <item><description>4: No answer.</description></item>
        /// <item><description>5: Rejected.</description></item>
        /// <item><description>6: Call failed.</description></item>
        /// <item><description>7: Canceled by agent.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("CallStatus")]
        [Validation(Required=false)]
        public int? CallStatus { get; set; }

        /// <summary>
        /// <para>The end time of the outbound call, which is the record creation time. Format: yyyy-MM-dd HH:mm:ss.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-18 23:59:59</para>
        /// </summary>
        [NameInMap("CallTimeEnd")]
        [Validation(Required=false)]
        public string CallTimeEnd { get; set; }

        /// <summary>
        /// <para>The start time of the outbound call, which is the record creation time. Format: yyyy-MM-dd HH:mm:ss.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-18 00:00:00</para>
        /// </summary>
        [NameInMap("CallTimeStart")]
        [Validation(Required=false)]
        public string CallTimeStart { get; set; }

        /// <summary>
        /// <para>The caller name for exact search.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Li Si</para>
        /// </summary>
        [NameInMap("CallerName")]
        [Validation(Required=false)]
        public string CallerName { get; set; }

        /// <summary>
        /// <para>The customer name for fuzzy search.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Example Technology Co., Ltd</para>
        /// </summary>
        [NameInMap("CustomerName")]
        [Validation(Required=false)]
        public string CustomerName { get; set; }

        /// <summary>
        /// <para>The language code for display.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <para>The lead name for fuzzy search.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cloud server purchase intention</para>
        /// </summary>
        [NameInMap("LeadName")]
        [Validation(Required=false)]
        public string LeadName { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNum")]
        [Validation(Required=false)]
        public int? PageNum { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Minimum value: 1. Maximum value: 100. Default value: 50.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The last four digits of the phone number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8000</para>
        /// </summary>
        [NameInMap("PhoneLast4")]
        [Validation(Required=false)]
        public string PhoneLast4 { get; set; }

        /// <summary>
        /// <para>The field used for sorting. Valid value: callStartTime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>callStartTime</para>
        /// </summary>
        [NameInMap("SortField")]
        [Validation(Required=false)]
        public string SortField { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values: asc, desc.</para>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("SortOrder")]
        [Validation(Required=false)]
        public string SortOrder { get; set; }

        /// <summary>
        /// <para>The UID of the partner whose records you want to view. This parameter takes effect only when called by a primary account and must be consistent with the partner to which the caller belongs. Otherwise, the query is performed based on the caller identity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("ViewPartnerUid")]
        [Validation(Required=false)]
        public long? ViewPartnerUid { get; set; }

        /// <summary>
        /// <para>The UID of the RAM user whose records you want to view. This parameter takes effect only when called by a RAM user and must be consistent with the caller. Otherwise, the query is performed based on the caller identity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("ViewRamUid")]
        [Validation(Required=false)]
        public long? ViewRamUid { get; set; }

    }

}
