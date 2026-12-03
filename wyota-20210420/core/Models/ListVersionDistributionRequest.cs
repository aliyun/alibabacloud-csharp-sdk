// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class ListVersionDistributionRequest : TeaModel {
        /// <summary>
        /// <para>The endpoint type. Valid values: 1: hardware endpoint. 2: software endpoint. 3: secure browser plug-in. 4: GuestOS application. 5: DingTalk Wuying plug-in. 6: cloud application component. 7: Cloud Hub. 8: H5.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ClientType")]
        [Validation(Required=false)]
        public int? ClientType { get; set; }

        /// <summary>
        /// <para>Specifies whether the endpoint is managed. Valid values: true: The endpoint is managed. false: The endpoint is not managed. If you do not specify this parameter, all endpoints are queried.</para>
        /// </summary>
        [NameInMap("InManage")]
        [Validation(Required=false)]
        public bool? InManage { get; set; }

        /// <summary>
        /// <para>The business type. Default value: enterprise.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise</para>
        /// </summary>
        [NameInMap("MainBizType")]
        [Validation(Required=false)]
        public string MainBizType { get; set; }

        /// <summary>
        /// <para>The endpoint model.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AS05-2DCXG</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>The version type. Valid values: SYS: system version. APP: application version.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYS</para>
        /// </summary>
        [NameInMap("VersionType")]
        [Validation(Required=false)]
        public string VersionType { get; set; }

    }

}
