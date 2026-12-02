// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class UpdateRCSSignatureRequest : TeaModel {
        /// <summary>
        /// <para>The industry type code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>01: Agriculture, forestry, animal husbandry, and fishery.</description></item>
        /// <item><description>02: Mining.</description></item>
        /// <item><description>03: Manufacturing.</description></item>
        /// <item><description>04: Production and supply of electricity, gas, and water.</description></item>
        /// <item><description>05: Construction.</description></item>
        /// <item><description>06: Transportation, storage, and postal services.</description></item>
        /// <item><description>07: Information transmission, software, and information technology services.</description></item>
        /// <item><description>08: Wholesale and retail.</description></item>
        /// <item><description>09: Accommodation and catering.</description></item>
        /// <item><description>10: Finance.</description></item>
        /// <item><description>11: Real estate.</description></item>
        /// <item><description>12: Leasing and business services.</description></item>
        /// <item><description>13: Scientific research and technology services.</description></item>
        /// <item><description>14: Water conservancy, environment, and public facilities management.</description></item>
        /// <item><description>15: Residential services, repairs, and other services.</description></item>
        /// <item><description>16: Education.</description></item>
        /// <item><description>17: Health, social security, and social welfare.</description></item>
        /// <item><description>18: Culture, sports, and entertainment.</description></item>
        /// <item><description>19: Public administration and social organizations.</description></item>
        /// <item><description>20: International organizations.</description></item>
        /// <item><description>21: National defense.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01</para>
        /// </summary>
        [NameInMap("Category")]
        [Validation(Required=false)]
        public long? Category { get; set; }

        /// <summary>
        /// <para>The description. English double quotation marks, backslashes, and emoji characters are not allowed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Aliyun official Chatbot</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The latitude of the address location. The value must be in numeric format with up to three decimal places.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30.000</para>
        /// </summary>
        [NameInMap("Latitude")]
        [Validation(Required=false)]
        public string Latitude { get; set; }

        /// <summary>
        /// <para>The fileKey of the logo image.</para>
        /// <list type="bullet">
        /// <item><description><para>Call the <a href="~~GetOSSInfoForUploadFile~~">GetOSSInfoForUploadFile</a> operation to retrieve OSS configuration information. Set the BusinessType parameter to fcMediasms, upload the image to OSS, and then obtain the fileKey. For more information, see <a href="https://www.alibabacloud.com/help/en/sms/upload-files-through-oss">Upload files through OSS</a>.</para>
        /// </description></item>
        /// <item><description><para>The logo image must not exceed 50 KB in size and must be 400 × 400 pixels.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Logo")]
        [Validation(Required=false)]
        public string Logo { get; set; }

        /// <summary>
        /// <para>The longitude of the address location. The value must be in numeric format with up to three decimal places.</para>
        /// 
        /// <b>Example:</b>
        /// <para>120.000</para>
        /// </summary>
        [NameInMap("Longitude")]
        [Validation(Required=false)]
        public string Longitude { get; set; }

        /// <summary>
        /// <para>The office address. Chinese or English square brackets are not allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>No.XX, XX Road, Xihu District, Hangzhou</para>
        /// </summary>
        [NameInMap("OfficeAddress")]
        [Validation(Required=false)]
        public string OfficeAddress { get; set; }

        /// <summary>
        /// <para>The service email address. Chinese characters are not allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:service@example.com">service@example.com</a></para>
        /// </summary>
        [NameInMap("ServiceEmail")]
        [Validation(Required=false)]
        public string ServiceEmail { get; set; }

        /// <summary>
        /// <para>The service phone number. Chinese characters are not allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400-800-****</para>
        /// </summary>
        [NameInMap("ServicePhone")]
        [Validation(Required=false)]
        public string ServicePhone { get; set; }

        /// <summary>
        /// <para>The URL of the terms of service. The value must start with http:// or https://.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.example.com/terms">https://www.example.com/terms</a></para>
        /// </summary>
        [NameInMap("ServiceTerms")]
        [Validation(Required=false)]
        public string ServiceTerms { get; set; }

        /// <summary>
        /// <para>The URL of the service website. The value must start with http:// or https://.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.example.com">https://www.example.com</a></para>
        /// </summary>
        [NameInMap("ServiceWebsite")]
        [Validation(Required=false)]
        public string ServiceWebsite { get; set; }

        /// <summary>
        /// <para>The signature name. The signature name cannot be modified. It is used only to locate the 5G signature to edit. The value must be an existing, active text SMS signature.</para>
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
