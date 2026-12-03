// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateQuotaRequest : TeaModel {
        /// <summary>
        /// <para>The billing method. Valid values: payasyougo (pay-as-you-go) and subscription (subscription).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>payasyougo</para>
        /// </summary>
        [NameInMap("chargeType")]
        [Validation(Required=false)]
        public string ChargeType { get; set; }

        /// <summary>
        /// <para>The commodity code. For example, on the Alibaba Cloud China site, the commodity code is odps for pay-as-you-go and odpsplus for subscription. On the Alibaba Cloud International site, the commodity code is odps_intl for pay-as-you-go and odpsplus_intl for subscription.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>odps</para>
        /// </summary>
        [NameInMap("commodityCode")]
        [Validation(Required=false)]
        public string CommodityCode { get; set; }

        /// <summary>
        /// <para>The commodity specifications of the quota.</para>
        /// <remarks>
        /// <para>Notice: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><para>Required only when the billing method is subscription.
        /// The minimum value for cu is 50.
        /// ord_time supports month and year.</para>
        /// </description></item>
        /// <item><description><para>commodityData cannot be modified after the quota is created. To modify the specifications, use the MaxCompute console.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;CU&quot;:50,&quot;ord_time&quot;:&quot;1:Month&quot;,&quot;autoRenew&quot;:false}</para>
        /// </summary>
        [NameInMap("commodityData")]
        [Validation(Required=false)]
        public string CommodityData { get; set; }

        /// <summary>
        /// <remarks>
        /// <para>Notice: Required only when the billing method is subscription.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>MyQuota</para>
        /// </summary>
        [NameInMap("partNickName")]
        [Validation(Required=false)]
        public string PartNickName { get; set; }

    }

}
