// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class SaveBatchTaskForReserveDropListDomainRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the contact template.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123123</para>
        /// </summary>
        [NameInMap("ContactTemplateId")]
        [Validation(Required=false)]
        public string ContactTemplateId { get; set; }

        /// <summary>
        /// <para>The list of domain names.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Domains")]
        [Validation(Required=false)]
        public List<SaveBatchTaskForReserveDropListDomainRequestDomains> Domains { get; set; }
        public class SaveBatchTaskForReserveDropListDomainRequestDomains : TeaModel {
            /// <summary>
            /// <para>The custom DNS1.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is available and required only when <b>OrderActivateParam.N.AliyunDns</b> is set to <b>false</b>.</description></item>
            /// <item><description>Make sure that the custom DNS servers are correct. Otherwise, the registration may fail.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>ns11.big<a href="http://www.com">www.com</a></para>
            /// </summary>
            [NameInMap("Dns1")]
            [Validation(Required=false)]
            public string Dns1 { get; set; }

            /// <summary>
            /// <para>The custom DNS2.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is available and required only when <b>AliyunDns</b> is set to <b>false</b>.</description></item>
            /// <item><description>Make sure that the custom DNS servers are correct. Otherwise, the registration may fail.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>nsb.263idc.net</para>
            /// </summary>
            [NameInMap("Dns2")]
            [Validation(Required=false)]
            public string Dns2 { get; set; }

            /// <summary>
            /// <para>The Wanwang domain name.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public string DomainName { get; set; }

        }

    }

}
