// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class DescDomainResponseBody : TeaModel {
        /// <summary>
        /// <para>The CNAME verification status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Successful.</description></item>
        /// <item><description>1: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CnameAuthStatus")]
        [Validation(Required=false)]
        public string CnameAuthStatus { get; set; }

        /// <summary>
        /// <para>Indicates whether the host record of the CNAME record is modified. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Modified. Changing the value back to the original value is also considered a modification.</description></item>
        /// <item><description>0: Not modified.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("CnameConfirmStatus")]
        [Validation(Required=false)]
        public string CnameConfirmStatus { get; set; }

        /// <summary>
        /// <para>The custom part of the CNAME host record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dmtrace</para>
        /// </summary>
        [NameInMap("CnameRecord")]
        [Validation(Required=false)]
        public string CnameRecord { get; set; }

        /// <summary>
        /// <para>The creation time in ISO 8601 UTC format, accurate to the minute.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-03-19T12:49Z</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>Indicates whether the domain name is the default domain name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: No. <b>[Deprecated]</b></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("DefaultDomain")]
        [Validation(Required=false)]
        public string DefaultDomain { get; set; }

        /// <summary>
        /// <para>The DKIM verification status, which indicates whether the DKIM record configured in DNS has passed the verification. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Passed.</description></item>
        /// <item><description>1: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("DkimAuthStatus")]
        [Validation(Required=false)]
        public string DkimAuthStatus { get; set; }

        /// <summary>
        /// <para>The DKIM public key value, which is the value of the DKIM record that you need to configure in DNS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v=DKIM1; k=rsa; p=MIGfMA0GCSqGSI...</para>
        /// </summary>
        [NameInMap("DkimPublicKey")]
        [Validation(Required=false)]
        public string DkimPublicKey { get; set; }

        /// <summary>
        /// <para>The DKIM host record, which is the key of the DKIM record that you need to configure in DNS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun-cn-hangzhou._domainkey.hangzhou26</para>
        /// </summary>
        [NameInMap("DkimRR")]
        [Validation(Required=false)]
        public string DkimRR { get; set; }

        /// <summary>
        /// <para>The length of the RSA key used for DKIM, such as 1024 or 2048.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("DkimRsaLength")]
        [Validation(Required=false)]
        public int? DkimRsaLength { get; set; }

        /// <summary>
        /// <para>The DMARC verification status, which indicates whether the DMARC record configured in DNS has passed the verification. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Passed.</description></item>
        /// <item><description>1: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DmarcAuthStatus")]
        [Validation(Required=false)]
        public int? DmarcAuthStatus { get; set; }

        /// <summary>
        /// <para>The DMARC host record value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>_dmarc.example</para>
        /// </summary>
        [NameInMap("DmarcHostRecord")]
        [Validation(Required=false)]
        public string DmarcHostRecord { get; set; }

        /// <summary>
        /// <para>The DMARC record value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v=DMARC1;p=none;rua=mailto:<a href="mailto:dmarc_report@service.aliyun.com">dmarc_report@service.aliyun.com</a></para>
        /// </summary>
        [NameInMap("DmarcRecord")]
        [Validation(Required=false)]
        public string DmarcRecord { get; set; }

        /// <summary>
        /// <para>The DMARC record value resolved through the public domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v=DMARC1;p=none;rua=mailto:<a href="mailto:dmarc_report@service.aliyun.com">dmarc_report@service.aliyun.com</a></para>
        /// </summary>
        [NameInMap("DnsDmarc")]
        [Validation(Required=false)]
        public string DnsDmarc { get; set; }

        /// <summary>
        /// <para>The MX record value resolved through the public domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mx01.dm.aliyun.com</para>
        /// </summary>
        [NameInMap("DnsMx")]
        [Validation(Required=false)]
        public string DnsMx { get; set; }

        /// <summary>
        /// <para>The SPF record value resolved through the public domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v=spf1 include:spf1.dm.aliyun.com -all</para>
        /// </summary>
        [NameInMap("DnsSpf")]
        [Validation(Required=false)]
        public string DnsSpf { get; set; }

        /// <summary>
        /// <para>The ownership record value resolved through the public domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0c40d5f125af4e42892a</para>
        /// </summary>
        [NameInMap("DnsTxt")]
        [Validation(Required=false)]
        public string DnsTxt { get; set; }

        /// <summary>
        /// <para>The domain name ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>158910</para>
        /// </summary>
        [NameInMap("DomainId")]
        [Validation(Required=false)]
        public string DomainId { get; set; }

        /// <summary>
        /// <para>The domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test.example.net</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The domain name status, which indicates whether the verification is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Available. The verification is successful.</description></item>
        /// <item><description><b>1</b>: Unavailable. The verification fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DomainStatus")]
        [Validation(Required=false)]
        public string DomainStatus { get; set; }

        /// <summary>
        /// <para>The ownership record provided by the DirectMail console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0c40d5f125af4e42892a</para>
        /// </summary>
        [NameInMap("DomainType")]
        [Validation(Required=false)]
        public string DomainType { get; set; }

        /// <summary>
        /// <para>The domain name version. A value of 0 indicates the legacy version, and a value of 1 indicates the new version. The configuration items required to pass the verification vary based on the version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("DomainVersion")]
        [Validation(Required=false)]
        public int? DomainVersion { get; set; }

        /// <summary>
        /// <para>The host record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("HostRecord")]
        [Validation(Required=false)]
        public string HostRecord { get; set; }

        /// <summary>
        /// <para>The ICP filing status. A value of <b>1</b> indicates that the domain name is filed. A value of <b>0</b> indicates that the domain name is not filed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("IcpStatus")]
        [Validation(Required=false)]
        public string IcpStatus { get; set; }

        /// <summary>
        /// <para>The MX verification status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Successful.</description></item>
        /// <item><description>1: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MxAuthStatus")]
        [Validation(Required=false)]
        public string MxAuthStatus { get; set; }

        /// <summary>
        /// <para>The MX record value provided by the DirectMail console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mx01.dm.aliyun.com</para>
        /// </summary>
        [NameInMap("MxRecord")]
        [Validation(Required=false)]
        public string MxRecord { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>51B74264-46B4-43C8-A9A0-6B8E8BC04F34</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The SPF verification status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Successful.</description></item>
        /// <item><description>1: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SpfAuthStatus")]
        [Validation(Required=false)]
        public string SpfAuthStatus { get; set; }

        /// <summary>
        /// <para>The SPF record value provided by the DirectMail console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>include:spf1.dm.aliyun.com</para>
        /// </summary>
        [NameInMap("SpfRecord")]
        [Validation(Required=false)]
        public string SpfRecord { get; set; }

        /// <summary>
        /// <para>The SPF record. Previously, the SPF display content needed to be calculated by the client based on the spfRecord field in the response. The new spfRecordV2 field replaces spfRecord, and the client can directly display the value of this field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v=spf1 include:spf1.dm.aliyun.com -all</para>
        /// </summary>
        [NameInMap("SpfRecordV2")]
        [Validation(Required=false)]
        public string SpfRecordV2 { get; set; }

        /// <summary>
        /// <para>The primary domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("TlDomainName")]
        [Validation(Required=false)]
        public string TlDomainName { get; set; }

        /// <summary>
        /// <para>The CNAME record value provided by the DirectMail console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tracedm.aliyuncs.com</para>
        /// </summary>
        [NameInMap("TracefRecord")]
        [Validation(Required=false)]
        public string TracefRecord { get; set; }

    }

}
