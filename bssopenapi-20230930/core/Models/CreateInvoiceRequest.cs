// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class CreateInvoiceRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the invoice amount. Two decimal places are supported.</para>
        /// <list type="bullet">
        /// <item><description>If you do not specify this parameter, the invoice is issued for the total invoiceable amount of all invoiceCandidateIds.</description></item>
        /// <item><description>If you specify this parameter, the invoice is issued for the specified amount. The specified amount cannot exceed the total invoiceable amount of all invoiceCandidateIds.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0.01</para>
        /// </summary>
        [NameInMap("Amount")]
        [Validation(Required=false)]
        public string Amount { get; set; }

        /// <summary>
        /// <para>The list of enterprises and accounts. If this parameter is left empty, the current account is queried.</para>
        /// </summary>
        [NameInMap("EcIdAccountIds")]
        [Validation(Required=false)]
        public List<CreateInvoiceRequestEcIdAccountIds> EcIdAccountIds { get; set; }
        public class CreateInvoiceRequestEcIdAccountIds : TeaModel {
            /// <summary>
            /// <para>The list of accounts to access. If this parameter is left empty, all accounts under the current entity ID are selected.</para>
            /// </summary>
            [NameInMap("AccountIds")]
            [Validation(Required=false)]
            public List<long?> AccountIds { get; set; }

            /// <summary>
            /// <para>The enterprise entity ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("EcId")]
            [Validation(Required=false)]
            public string EcId { get; set; }

        }

        /// <summary>
        /// <para>The list of invoice candidate IDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("InvoiceCandidateIds")]
        [Validation(Required=false)]
        public List<string> InvoiceCandidateIds { get; set; }

        /// <summary>
        /// <para>The invoice mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Independent invoicing. The consumption of multiple accounts under an enterprise is invoiced independently for each account.</description></item>
        /// <item><description>1: Consolidated invoicing. The consumption of multiple accounts under an enterprise is invoiced in a consolidated manner based on the invoicing entity.
        /// If only one account is specified in the AccountIds parameter, independent invoicing is used.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("InvoiceMode")]
        [Validation(Required=false)]
        public int? InvoiceMode { get; set; }

        /// <summary>
        /// <para>The invoice remark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Remark</para>
        /// </summary>
        [NameInMap("InvoiceRemark")]
        [Validation(Required=false)]
        public string InvoiceRemark { get; set; }

        /// <summary>
        /// <para>The invoice title ID. You can obtain the ID by calling the ListInvoiceTitle operation for the current logon account.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("InvoiceTitleId")]
        [Validation(Required=false)]
        public string InvoiceTitleId { get; set; }

        /// <summary>
        /// <para>The invoice type.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("InvoiceType")]
        [Validation(Required=false)]
        public int? InvoiceType { get; set; }

        /// <summary>
        /// <para>The level-1 sales site ID. If this parameter is left empty, the site ID of the current user is used by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2684201000001</para>
        /// </summary>
        [NameInMap("Nbid")]
        [Validation(Required=false)]
        public string Nbid { get; set; }

        /// <summary>
        /// <para>The list of email addresses that receive the invoice. You can specify up to three email addresses.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("RecipientEmails")]
        [Validation(Required=false)]
        public List<string> RecipientEmails { get; set; }

    }

}
