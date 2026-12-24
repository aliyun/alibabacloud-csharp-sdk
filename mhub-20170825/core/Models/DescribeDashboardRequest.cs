// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mhub20170825.Models
{
    public class DescribeDashboardRequest : TeaModel {
        /// <summary>
        /// <para>The AppKey of the application, which uniquely identifies the application.</para>
        /// 
        /// <b>Example:</b>
        /// <para>29201799</para>
        /// </summary>
        [NameInMap("AppKey")]
        [Validation(Required=false)]
        public string AppKey { get; set; }

        /// <summary>
        /// <para>The application type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: iOS.</description></item>
        /// <item><description>2: Android.</description></item>
        /// <item><description>8: Mobi web client.</description></item>
        /// <item><description>9: Mobi mobile client.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AppType")]
        [Validation(Required=false)]
        public int? AppType { get; set; }

        /// <summary>
        /// <para>The application version. Default value: the latest version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4.8</para>
        /// </summary>
        [NameInMap("AppVersion")]
        [Validation(Required=false)]
        public string AppVersion { get; set; }

        /// <summary>
        /// <para>The end time of the query. The value is a UNIX timestamp accurate to milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1681985390256</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>An unused field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>deprecated</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The sub-query action. This parameter takes effect only when ServiceName is set to apm. Valid sub-queries: query application versions, query performance monitoring overview, and query crash overview.</para>
        /// 
        /// <b>Example:</b>
        /// <para>queryAppVersions</para>
        /// </summary>
        [NameInMap("ProxyAction")]
        [Validation(Required=false)]
        public string ProxyAction { get; set; }

        /// <summary>
        /// <para>The product name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mqc</para>
        /// </summary>
        [NameInMap("ServiceName")]
        [Validation(Required=false)]
        public string ServiceName { get; set; }

        /// <summary>
        /// <para>The start time of the query. The value is a UNIX timestamp accurate to milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1681369984564</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

    }

}
