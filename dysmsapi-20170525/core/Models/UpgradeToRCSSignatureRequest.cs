// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class UpgradeToRCSSignatureRequest : TeaModel {
        /// <summary>
        /// <para>The industry type number.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Category")]
        [Validation(Required=false)]
        public long? Category { get; set; }

        /// <summary>
        /// <para>The description. Must not contain double quotation marks, backslashes, or emoji.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Aliyun official Chatbot</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The latitude of the address location. Must be in numeric format with up to three decimal places.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30.000</para>
        /// </summary>
        [NameInMap("Latitude")]
        [Validation(Required=false)]
        public string Latitude { get; set; }

        /// <summary>
        /// <para>The fileKey of the logo image. Obtain this value by uploading the image through the <a href="~~GetOSSInfoForUploadFile~~">GetOSSInfoForUploadFile</a> operation. The logo image must not exceed 50 KB in size and must be 400 × 400 pixels.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Logo")]
        [Validation(Required=false)]
        public string Logo { get; set; }

        /// <summary>
        /// <para>The longitude of the address location. Must be in numeric format with up to three decimal places.</para>
        /// 
        /// <b>Example:</b>
        /// <para>120.000</para>
        /// </summary>
        [NameInMap("Longitude")]
        [Validation(Required=false)]
        public string Longitude { get; set; }

        /// <summary>
        /// <para>The office address. Must not contain square brackets in Chinese or English.</para>
        /// 
        /// <b>Example:</b>
        /// <para>No.XX, XX Road, Xihu District, Hangzhou</para>
        /// </summary>
        [NameInMap("OfficeAddress")]
        [Validation(Required=false)]
        public string OfficeAddress { get; set; }

        /// <summary>
        /// <para>The service email address. Must not contain Chinese characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:service@example.com">service@example.com</a></para>
        /// </summary>
        [NameInMap("ServiceEmail")]
        [Validation(Required=false)]
        public string ServiceEmail { get; set; }

        /// <summary>
        /// <para>The service phone number. Must not contain Chinese characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400-800-****</para>
        /// </summary>
        [NameInMap("ServicePhone")]
        [Validation(Required=false)]
        public string ServicePhone { get; set; }

        /// <summary>
        /// <para>The URL of the terms of service. Must start with <c>http://</c> or <c>https://</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.example.com/terms">https://www.example.com/terms</a></para>
        /// </summary>
        [NameInMap("ServiceTerms")]
        [Validation(Required=false)]
        public string ServiceTerms { get; set; }

        /// <summary>
        /// <para>The URL of the service website. Must start with <c>http://</c> or <c>https://</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.example.com">https://www.example.com</a></para>
        /// </summary>
        [NameInMap("ServiceWebsite")]
        [Validation(Required=false)]
        public string ServiceWebsite { get; set; }

        /// <summary>
        /// <para>The signature name. Must be an existing, available SMS signature.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

    }

}
