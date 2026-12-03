// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class SenderStatisticsDetailByParamRequest : TeaModel {
        /// <summary>
        /// <para>The sender address. If you do not specify this parameter, all sender addresses are queried.</para>
        /// <remarks>
        /// <para>You can leave <b>AccountName</b>, <b>TagName</b>, and <b>ToAddress</b> unspecified. If you specify any of these parameters, you can pass only one of them. You cannot pass a combination of two or more parameters.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>s***@example.net</para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>The ID of the configuration set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>95437e39-5433-4c6c-8b66-0c4eac2f4d97</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("ConfigSetId")]
        [Validation(Required=false)]
        public string ConfigSetId { get; set; }

        /// <summary>
        /// <para>The end time. The time span between the start time and the end time cannot exceed 30 days. Format: yyyy-MM-dd HH:mm.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-04-29 00:00</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The ID of the dedicated IP address pool.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e42a4d8e-66e0-4ea3-88aa-74c66c661cef</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("IpPoolId")]
        [Validation(Required=false)]
        public string IpPoolId { get; set; }

        /// <summary>
        /// <para>Specifies the number of results to return for the current request. Valid values: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Length")]
        [Validation(Required=false)]
        public int? Length { get; set; }

        /// <summary>
        /// <para>The offset for pagination. If more results are available, set the return value to the NextStart parameter in the next request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>90f0243616#203#a***@example.net-1658817837#a***@example.net.247475288187</para>
        /// </summary>
        [NameInMap("NextStart")]
        [Validation(Required=false)]
        public string NextStart { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The start time. The time span between the start time and the end time cannot exceed 30 days. Format: yyyy-MM-dd HH:mm.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-04-28 00:00</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The delivery result. If you do not specify this parameter, all statuses are queried. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Success.</description></item>
        /// <item><description>2: Invalid address.</description></item>
        /// <item><description>3: Spam.</description></item>
        /// <item><description>4: Failure.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

        /// <summary>
        /// <para>The email tag. If you do not specify this parameter, all tags are queried.
        /// When you send emails over SMTP, refer to the email tracking example to specify the TagName field and its corresponding value for the X-AliDM-Trace field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EmailQuestionnaireHelioscam</para>
        /// </summary>
        [NameInMap("TagName")]
        [Validation(Required=false)]
        public string TagName { get; set; }

        /// <summary>
        /// <para>The recipient address. If you do not specify this parameter, all recipient addresses are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b***@example.net</para>
        /// </summary>
        [NameInMap("ToAddress")]
        [Validation(Required=false)]
        public string ToAddress { get; set; }

    }

}
