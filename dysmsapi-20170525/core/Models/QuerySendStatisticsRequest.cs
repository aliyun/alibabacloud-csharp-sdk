// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QuerySendStatisticsRequest : TeaModel {
        /// <summary>
        /// <para>The end date. Format: yyyyMMdd.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20201003</para>
        /// </summary>
        [NameInMap("EndDate")]
        [Validation(Required=false)]
        public string EndDate { get; set; }

        /// <summary>
        /// <para>The scope of SMS sending. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>1</b>: Domestic SMS sending records.</para>
        /// </description></item>
        /// <item><description><para><b>2</b>: International/Hong Kong, Macao, and Taiwan SMS sending records.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("IsGlobe")]
        [Validation(Required=false)]
        public int? IsGlobe { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The current page number.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageIndex")]
        [Validation(Required=false)]
        public int? PageIndex { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Valid values: <b>1</b> to <b>50</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The signature name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Platform</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The specification code of Short Message Service.</para>
        /// </summary>
        [NameInMap("SkuCode")]
        [Validation(Required=false)]
        public string SkuCode { get; set; }

        /// <summary>
        /// <para>The start date. Format: yyyyMMdd.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20201002</para>
        /// </summary>
        [NameInMap("StartDate")]
        [Validation(Required=false)]
        public string StartDate { get; set; }

        /// <summary>
        /// <para>The templatetype. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>0</b>: Authenticate code.</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: Notification message.</para>
        /// </description></item>
        /// <item><description><para><b>2</b>: Promotional message. Supported only for enterprise customers.</para>
        /// </description></item>
        /// <item><description><para><b>3</b>: International/Hong Kong, Macao, and Taiwan message. Supported only for enterprise customers.</para>
        /// </description></item>
        /// <item><description><para><b>7</b>: Digital message.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("TemplateType")]
        [Validation(Required=false)]
        public int? TemplateType { get; set; }

    }

}
