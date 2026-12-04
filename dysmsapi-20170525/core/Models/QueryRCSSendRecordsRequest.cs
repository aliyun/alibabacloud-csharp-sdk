// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRCSSendRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the sending receipt (business serial number).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public long? BizId { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public long? CurrentPage { get; set; }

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
        /// <para>The plaintext mobile phone number of the recipient. Exact match is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13900001234</para>
        /// </summary>
        [NameInMap("PhoneNumber")]
        [Validation(Required=false)]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// <para>The unique ID of the 5G message (RcsId). Exact match is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8f3a1c2e-5b7d-4e9a-9c1f-2d3e4f5a6b7c</para>
        /// </summary>
        [NameInMap("RcsId")]
        [Validation(Required=false)]
        public string RcsId { get; set; }

        /// <summary>
        /// <para>The read status. Valid values: UNKNOWN (unknown) and READ (read).</para>
        /// 
        /// <b>Example:</b>
        /// <para>READ</para>
        /// </summary>
        [NameInMap("ReadStatus")]
        [Validation(Required=false)]
        public string ReadStatus { get; set; }

        /// <summary>
        /// <para>The sending status. Valid values: SENDING, SEND_SUCCESS, and SEND_FAILED.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SEND_SUCCESS</para>
        /// </summary>
        [NameInMap("SendStatus")]
        [Validation(Required=false)]
        public string SendStatus { get; set; }

        /// <summary>
        /// <para>The end time of the sending time range (inclusive). The end time cannot be earlier than the start time. A single request can span a maximum of 31 days.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-24 23:59:59</para>
        /// </summary>
        [NameInMap("SendTimeEnd")]
        [Validation(Required=false)]
        public string SendTimeEnd { get; set; }

        /// <summary>
        /// <para>The start time of the sending time range (inclusive). The format is yyyy-MM-dd HH:mm:ss. You can query data from up to six months ago.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-01 00:00:00</para>
        /// </summary>
        [NameInMap("SendTimeStart")]
        [Validation(Required=false)]
        public string SendTimeStart { get; set; }

        /// <summary>
        /// <para>The type of the sent message. Valid values: INPUT (proactive sending) and REPLY (reply message).</para>
        /// 
        /// <b>Example:</b>
        /// <para>INPUT</para>
        /// </summary>
        [NameInMap("SendType")]
        [Validation(Required=false)]
        public string SendType { get; set; }

        /// <summary>
        /// <para>The name of the signature.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[Test Signature]</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The code of the 5G template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMS_123456789</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

        /// <summary>
        /// <para>The format of the template. Valid values: PLAIN_TEXT (plain text) and RCS (rich media).</para>
        /// 
        /// <b>Example:</b>
        /// <para>PLAIN_TEXT</para>
        /// </summary>
        [NameInMap("TemplateFormat")]
        [Validation(Required=false)]
        public string TemplateFormat { get; set; }

    }

}
