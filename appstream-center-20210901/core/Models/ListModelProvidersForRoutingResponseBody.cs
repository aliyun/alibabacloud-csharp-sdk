// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class ListModelProvidersForRoutingResponseBody : TeaModel {
        /// <summary>
        /// <para>The candidate results of the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ProviderList&quot;:[{&quot;ProviderName&quot;:&quot;seedance&quot;,&quot;Name&quot;:&quot;Seedance&quot;,&quot;ProviderType&quot;:&quot;Managed&quot;}]}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListModelProvidersForRoutingResponseBodyData Data { get; set; }
        public class ListModelProvidersForRoutingResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The additional third-party providers available for the current scenario.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;ProviderName&quot;:&quot;seedance&quot;,&quot;Name&quot;:&quot;Seedance&quot;,&quot;ProviderType&quot;:&quot;Managed&quot;}]</para>
            /// </summary>
            [NameInMap("ProviderList")]
            [Validation(Required=false)]
            public List<ListModelProvidersForRoutingResponseBodyDataProviderList> ProviderList { get; set; }
            public class ListModelProvidersForRoutingResponseBodyDataProviderList : TeaModel {
                /// <summary>
                /// <para>The display name of the provider.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Seedance</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The provider code used to query candidate models.</para>
                /// 
                /// <b>Example:</b>
                /// <para>seedance</para>
                /// </summary>
                [NameInMap("ProviderName")]
                [Validation(Required=false)]
                public string ProviderName { get; set; }

                /// <summary>
                /// <para>The type of the provider.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Managed</para>
                /// </summary>
                [NameInMap("ProviderType")]
                [Validation(Required=false)]
                public string ProviderType { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID, which uniquely identifies the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
