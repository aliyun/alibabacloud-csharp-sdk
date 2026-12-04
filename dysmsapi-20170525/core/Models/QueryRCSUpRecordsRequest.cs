// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRCSUpRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The page number, starting from 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public long? CurrentPage { get; set; }

        /// <summary>
        /// <para>The unique ID of the replied 5G message. This field may not be present for upstream messages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8f3a1c2e-5b7d-4e9a-9c1f-2d3e4f5a6b7c</para>
        /// </summary>
        [NameInMap("InReplyToRcsId")]
        [Validation(Required=false)]
        public string InReplyToRcsId { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 50.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The phone number. Exact match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13900001234</para>
        /// </summary>
        [NameInMap("PhoneNumber")]
        [Validation(Required=false)]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// <para>The end time of the time range during which upstream messages are sent. The time range is a closed interval. The end time cannot be earlier than the start time. The maximum time span for a single request is 31 days.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-24 23:59:59</para>
        /// </summary>
        [NameInMap("SendTimeEnd")]
        [Validation(Required=false)]
        public string SendTimeEnd { get; set; }

        /// <summary>
        /// <para>The start time of the time range during which upstream messages are sent. The time range is a closed interval. Specify the time in the yyyy-MM-dd HH:mm:ss format. You can query records from up to six months ago.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-01 00:00:00</para>
        /// </summary>
        [NameInMap("SendTimeStart")]
        [Validation(Required=false)]
        public string SendTimeStart { get; set; }

        /// <summary>
        /// <para>The chatbot signature.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[Test signature]</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The template code corresponding to the InReplyToRcsId of the upstream record, if applicable.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMS_123456789</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

        /// <summary>
        /// <para>The upstream type. Valid values: INPUT (user-initiated input), REPLY (quick reply by the user), and ACTION (user click interaction).</para>
        /// 
        /// <b>Example:</b>
        /// <para>INPUT</para>
        /// </summary>
        [NameInMap("UpType")]
        [Validation(Required=false)]
        public string UpType { get; set; }

    }

}
