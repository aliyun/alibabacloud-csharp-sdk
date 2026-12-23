// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class OperateBatchDomainRequest : TeaModel {
        /// <summary>
        /// <para>The data submitted by the user. A maximum of 200 data entries are supported.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("DomainRecordInfo")]
        [Validation(Required=false)]
        public List<OperateBatchDomainRequestDomainRecordInfo> DomainRecordInfo { get; set; }
        public class OperateBatchDomainRequestDomainRecordInfo : TeaModel {
            /// <summary>
            /// <para>The domain name.</para>
            /// <remarks>
            /// <para>For the data submitted by the user, N starts from 1, and a maximum of 200 data entries are supported. Do not exceed 200 data entries due to HTTP request header limits.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("Domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

            /// <summary>
            /// <para>The source of the DNS resolution request. Default value: default.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("Line")]
            [Validation(Required=false)]
            public string Line { get; set; }

            /// <summary>
            /// <para>The new host record. This parameter is used only for modification operations and is not supported for external users.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mail</para>
            /// </summary>
            [NameInMap("NewRr")]
            [Validation(Required=false)]
            public string NewRr { get; set; }

            /// <summary>
            /// <para>The new record type code. This parameter is used only for modification operations and is not supported for external users.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AAAA</para>
            /// </summary>
            [NameInMap("NewType")]
            [Validation(Required=false)]
            public string NewType { get; set; }

            /// <summary>
            /// <para>The new record value. This parameter is used only for modification operations and is not supported for external users.</para>
            /// 
            /// <b>Example:</b>
            /// <para>114.92.XX.XX</para>
            /// </summary>
            [NameInMap("NewValue")]
            [Validation(Required=false)]
            public string NewValue { get; set; }

            /// <summary>
            /// <para>The priority of the MX record.</para>
            /// <para>Required when the record type is MX. Default value: 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public int? Priority { get; set; }

            /// <summary>
            /// <para>The host record.</para>
            /// <remarks>
            /// <para>Required when the batch operation type is <b>RR_ADD</b> or <b>RR_DEL</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>zhaohui</para>
            /// </summary>
            [NameInMap("Rr")]
            [Validation(Required=false)]
            public string Rr { get; set; }

            /// <summary>
            /// <para>The effective period. Unit: seconds. Default value: <em><b>600</b></em>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>600</para>
            /// </summary>
            [NameInMap("Ttl")]
            [Validation(Required=false)]
            public int? Ttl { get; set; }

            /// <summary>
            /// <para>The type of the DNS record. Examples: A, AAAA, TXT, MX, and CNAME.</para>
            /// <remarks>
            /// <para>Required when the batch operation type is <b>RR_ADD</b> or <b>RR_DEL</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>MX</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The value of the DNS record.</para>
            /// <remarks>
            /// <para>Required when the batch operation type is <b>RR_ADD</b> or <b>RR_DEL</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>fd87da3c4528844d45af39200155a905</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The language of the response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zh: Chinese.</description></item>
        /// <item><description>en: English.</description></item>
        /// </list>
        /// <para>Default value: zh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The type of the batch operation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>DOMAIN_ADD</b>: adds domain names in batches.</description></item>
        /// <item><description><b>DOMAIN_DEL</b>: deletes domain names in batches.</description></item>
        /// <item><description><b>RR_ADD</b>: adds DNS records in batches.</description></item>
        /// <item><description><b>RR_DEL</b>: deletes DNS records in batches. This operation deletes DNS records that meet the N.RR, N.VALUE, or N.RR&amp;N.VALUE conditions. If neither N.RR nor N.VALUE is specified, all DNS records under the domain name specified by DomainRecordInfo.N.Domain are deleted.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RR_ADD</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
