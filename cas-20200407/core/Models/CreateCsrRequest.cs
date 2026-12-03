// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class CreateCsrRequest : TeaModel {
        /// <summary>
        /// <para>The key algorithm for the CSR. Only RSA, SM2, and ECC are supported. For more information about key algorithms, see <a href="https://help.aliyun.com/document_detail/197871.html">Certificate purchasing guide</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RSA</para>
        /// </summary>
        [NameInMap("Algorithm")]
        [Validation(Required=false)]
        public string Algorithm { get; set; }

        /// <summary>
        /// <para>The primary domain name, also known as the common name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("CommonName")]
        [Validation(Required=false)]
        public string CommonName { get; set; }

        /// <summary>
        /// <para>The name of the organization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Beijing CSR Technology Co., Ltd</para>
        /// </summary>
        [NameInMap("CorpName")]
        [Validation(Required=false)]
        public string CorpName { get; set; }

        /// <summary>
        /// <para>The country or region code of the organization. For example, CN indicates China, and US indicates the United States.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CN</para>
        /// </summary>
        [NameInMap("CountryCode")]
        [Validation(Required=false)]
        public string CountryCode { get; set; }

        /// <summary>
        /// <para>The department that uses the certificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IT</para>
        /// </summary>
        [NameInMap("Department")]
        [Validation(Required=false)]
        public string Department { get; set; }

        /// <summary>
        /// <para>The length of the key algorithm.</para>
        /// <list type="bullet">
        /// <item><description>For the RSA algorithm, the length is typically 2048, 3072, or 4096.</description></item>
        /// <item><description>For the ECC and SM2 algorithms, the length is typically 256.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2048</para>
        /// </summary>
        [NameInMap("KeySize")]
        [Validation(Required=false)]
        public int? KeySize { get; set; }

        /// <summary>
        /// <para>The city where the company is located.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Beijing</para>
        /// </summary>
        [NameInMap("Locality")]
        [Validation(Required=false)]
        public string Locality { get; set; }

        /// <summary>
        /// <para>The name of the CSR. The name can be up to 50 characters in length and can contain only uppercase and lowercase letters, digits, underscores (_), hyphens (-), and periods (.).</para>
        /// 
        /// <b>Example:</b>
        /// <para>csr-123</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The province or region where the company is located.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Beijing</para>
        /// </summary>
        [NameInMap("Province")]
        [Validation(Required=false)]
        public string Province { get; set; }

        /// <summary>
        /// <para>The subject alternative names (SANs). These are other domain names for which you want to apply for the same SSL certificate. Separate multiple domain names with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyundoc.com,www.example.com">www.aliyundoc.com,www.example.com</a></para>
        /// </summary>
        [NameInMap("Sans")]
        [Validation(Required=false)]
        public string Sans { get; set; }

    }

}
