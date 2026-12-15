// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class OutboundQueryRecordListRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("CallStatus")]
        [Validation(Required=false)]
        public int? CallStatus { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-11-18 23:59:59</para>
        /// </summary>
        [NameInMap("CallTimeEnd")]
        [Validation(Required=false)]
        public string CallTimeEnd { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-11-18 00:00:00</para>
        /// </summary>
        [NameInMap("CallTimeStart")]
        [Validation(Required=false)]
        public string CallTimeStart { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>李四</para>
        /// </summary>
        [NameInMap("CallerName")]
        [Validation(Required=false)]
        public string CallerName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>示例科技有限公司</para>
        /// </summary>
        [NameInMap("CustomerName")]
        [Validation(Required=false)]
        public string CustomerName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>云服务器采购意向</para>
        /// </summary>
        [NameInMap("LeadName")]
        [Validation(Required=false)]
        public string LeadName { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNum")]
        [Validation(Required=false)]
        public int? PageNum { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>8000</para>
        /// </summary>
        [NameInMap("PhoneLast4")]
        [Validation(Required=false)]
        public string PhoneLast4 { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>callStartTime</para>
        /// </summary>
        [NameInMap("SortField")]
        [Validation(Required=false)]
        public string SortField { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("SortOrder")]
        [Validation(Required=false)]
        public string SortOrder { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("ViewPartnerUid")]
        [Validation(Required=false)]
        public long? ViewPartnerUid { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("ViewRamUid")]
        [Validation(Required=false)]
        public long? ViewRamUid { get; set; }

    }

}
