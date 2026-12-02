// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class GetCardSmsDetailsRequest : TeaModel {
        /// <summary>
        /// <para>The card SMS sending ID. You can obtain the value of the BizCardId field from the response when you call the <a href="https://help.aliyun.com/document_detail/434120.html">SendCardSms</a> or <a href="https://help.aliyun.com/document_detail/434119.html">SendBatchCardSms</a> operation to send card SMS messages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456^0</para>
        /// </summary>
        [NameInMap("BizCardId")]
        [Validation(Required=false)]
        public string BizCardId { get; set; }

        /// <summary>
        /// <para>The digital SMS sending ID. You can obtain the value of the BizDigitalId field from the response when you call the <a href="https://help.aliyun.com/document_detail/434120.html">SendCardSms</a> or <a href="https://help.aliyun.com/document_detail/434119.html">SendBatchCardSms</a> operation to send card SMS messages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12346^0</para>
        /// </summary>
        [NameInMap("BizDigitId")]
        [Validation(Required=false)]
        public string BizDigitId { get; set; }

        /// <summary>
        /// <para>The text SMS sending ID. You can obtain the value of the BizSmsId field from the response when you call the <a href="https://help.aliyun.com/document_detail/434120.html">SendCardSms</a> or <a href="https://help.aliyun.com/document_detail/434119.html">SendBatchCardSms</a> operation to send card SMS messages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234576^0</para>
        /// </summary>
        [NameInMap("BizSmsId")]
        [Validation(Required=false)]
        public string BizSmsId { get; set; }

        /// <summary>
        /// <para>The current page number when viewing sending records by page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public long? CurrentPage { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The number of card SMS records to display per page when viewing sending records by page.</para>
        /// <para>Valid values: 1 to 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The China-based mobile phone number that received the SMS message. Format: an 11-digit phone number, such as 1390000****.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1390000****</para>
        /// </summary>
        [NameInMap("PhoneNumber")]
        [Validation(Required=false)]
        public string PhoneNumber { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The date on which the card SMS message was sent. You can query records from the last 30 days.</para>
        /// <para>Format: yyyyMMdd. Example: 20240112.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20240112</para>
        /// </summary>
        [NameInMap("SendDate")]
        [Validation(Required=false)]
        public string SendDate { get; set; }

    }

}
