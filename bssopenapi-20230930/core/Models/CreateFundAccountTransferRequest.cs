// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class CreateFundAccountTransferRequest : TeaModel {
        /// <summary>
        /// <para>The transfer amount. The value must be greater than 0.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Amount")]
        [Validation(Required=false)]
        public string Amount { get; set; }

        /// <summary>
        /// <para>The currency.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CNY</para>
        /// </summary>
        [NameInMap("Currency")]
        [Validation(Required=false)]
        public string Currency { get; set; }

        /// <summary>
        /// <para>The asset type. Currently, only cash is supported. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cash: Cash.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cash</para>
        /// </summary>
        [NameInMap("FinanceType")]
        [Validation(Required=false)]
        public string FinanceType { get; set; }

        /// <summary>
        /// <para>The ID of the source account.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123212323</para>
        /// </summary>
        [NameInMap("FromFundAccountId")]
        [Validation(Required=false)]
        public long? FromFundAccountId { get; set; }

        /// <summary>
        /// <para>The remarks.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Remarks for the transfer</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The ID of the destination account.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11112231</para>
        /// </summary>
        [NameInMap("ToFundAccountId")]
        [Validation(Required=false)]
        public long? ToFundAccountId { get; set; }

        /// <summary>
        /// <para>The transfer type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>grant: Allocation.</description></item>
        /// <item><description>recycle: Revocation.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>grant</para>
        /// </summary>
        [NameInMap("TransferType")]
        [Validation(Required=false)]
        public string TransferType { get; set; }

    }

}
