// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class SearchCloudGtmInstanceConfigsRequest : TeaModel {
        /// <summary>
        /// <para>The language of the returned results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>zh-CN: Chinese.</para>
        /// </description></item>
        /// <item><description><para>en-US: English. This is the default value.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("AcceptLanguage")]
        [Validation(Required=false)]
        public string AcceptLanguage { get; set; }

        /// <summary>
        /// <para>The service availability status of the domain name instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>available: Available. The domain name is <b>enabled</b> and its health status is <b>normal</b>. The service availability status of the access domain name is <b>available</b>.</para>
        /// </description></item>
        /// <item><description><para>unavailable: Unavailable. The domain name is <b>disabled</b> or its health status is <b>exceptional</b>. The service availability status of the access domain name is <b>unavailable</b>.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>available</para>
        /// </summary>
        [NameInMap("AvailableStatus")]
        [Validation(Required=false)]
        public string AvailableStatus { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can customize the token value, but you must ensure that it is unique across different requests. The token can be up to 64 ASCII characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1ae05db4-10e7-11ef-b126-00163e24****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The enablement status of the domain name instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>enable: The instance is enabled, and the intelligent scheduling policy of the GTM instance takes effect.</para>
        /// </description></item>
        /// <item><description><para>disable: The instance is disabled, and the intelligent scheduling policy of the GTM instance is unavailable.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>enable</para>
        /// </summary>
        [NameInMap("EnableStatus")]
        [Validation(Required=false)]
        public string EnableStatus { get; set; }

        /// <summary>
        /// <para>The health status of the domain name instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>ok: Normal. All address pools referenced by the access domain name are available.</para>
        /// </description></item>
        /// <item><description><para>ok_alert: Warning. Some address pools referenced by the access domain name are unavailable. In this state, available address pools are resolved normally, and unavailable address pools stop being resolved.</para>
        /// </description></item>
        /// <item><description><para>exceptional: Exceptional. All address pools referenced by the access domain name are unavailable. In this case, addresses from the non-empty address pool with the smallest sequence number referenced by the instance are used for fallback resolution to help clients obtain resolution results as much as possible.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ok</para>
        /// </summary>
        [NameInMap("HealthStatus")]
        [Validation(Required=false)]
        public string HealthStatus { get; set; }

        /// <summary>
        /// <para>The instance ID of the Global Traffic Manager (GTM) 3.0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gtm-cn-wwo3a3h****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The paging Settings for the number of entries to return on each page in a paged query. Maximum value: <b>100</b>. Default value: <b>20</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The remark of the domain name instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The GTM access domain name. The format is the host record of the access domain name (the value of the ScheduleHostname parameter) plus the root domain or subdomain (the value of the ScheduleZoneName parameter).</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("ScheduleDomainName")]
        [Validation(Required=false)]
        public string ScheduleDomainName { get; set; }

        /// <summary>
        /// <para>The root domain (such as example.com) or subdomain (such as a.example.com) of the GTM access domain name. In most cases, this is a domain name hosted in the authoritative resolution of the Alibaba Cloud DNS parse console under the account to which the GTM instance belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("ScheduleZoneName")]
        [Validation(Required=false)]
        public string ScheduleZoneName { get; set; }

    }

}
