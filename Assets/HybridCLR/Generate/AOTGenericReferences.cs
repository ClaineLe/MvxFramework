using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

    // {{ AOT assemblies
    public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
    {
        "DOTween.dll",
        "Microsoft.Extensions.DependencyInjection.Abstractions.dll",
        "Microsoft.Extensions.Logging.Abstractions.dll",
        "MvxFramework.Runtime.dll",
        "Newtonsoft.Json.dll",
        "System.Core.dll",
        "UnityEngine.CoreModule.dll",
        "mscorlib.dll",
        "mvx-cross-source.dll",
        "mvx.cross.engine.dll",
    };
    // }}

    // {{ constraint implement type
    // }} 

    // {{ AOT generic types
    // DG.Tweening.Core.DOGetter<UnityEngine.Vector2>
    // DG.Tweening.Core.DOGetter<float>
    // DG.Tweening.Core.DOSetter<UnityEngine.Vector2>
    // DG.Tweening.Core.DOSetter<float>
    // Microsoft.Extensions.Logging.Logger<object>
    // MvvmCross.Base.MvxApplicableTo<object>
    // MvvmCross.Base.MvxValueEventArgs<object>
    // MvvmCross.Binding.Binders.IMvxNamedInstanceLookup<object>
    // MvvmCross.Binding.BindingContext.MvxFluentBindingDescription<object,object>
    // MvvmCross.Binding.BindingContext.MvxFluentBindingDescriptionSet<object,object>
    // MvvmCross.Plugin.Interactions.ViewModels.MvxDialogViewModelBase<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // MvvmCross.Plugin.Interactions.Views.MvxDialogView<object>
    // MvvmCross.ViewModels.IMvxViewModel<object>
    // MvvmCross.ViewModels.MvxInteraction<object>
    // MvvmCross.ViewModels.MvxPropertyChangingEventArgs<byte>
    // MvvmCross.ViewModels.MvxPropertyChangingEventArgs<float>
    // MvvmCross.ViewModels.MvxPropertyChangingEventArgs<int>
    // MvvmCross.ViewModels.MvxPropertyChangingEventArgs<object>
    // MvvmCross.ViewModels.MvxViewModel<object>
    // MvxCross.Bindings.MvxViewBindingSet.<>c__7<object,object,object>
    // MvxCross.Contracts.MvxEngineAppEntryAbstract<object>
    // MvxCross.ViewModels.MvxListItemViewModel<int>
    // MvxCross.ViewModels.MvxListItemViewModel<object>
    // MvxCross.ViewModels.MvxTabHostViewModel<object,object>
    // MvxCross.ViewModels.MvxTabItemViewModel<object>
    // MvxCross.Views.MvxEngineView<object>
    // MvxCross.Views.MvxListItemView<object>
    // MvxCross.Views.MvxModalMaskView<object>
    // System.Action<MvxFramework.Runtime.Bootstrap.MvxFrameTime>
    // System.Action<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Action<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Action<MvxGame.Domain.Battle.Formation.AttackCycleTiming>
    // System.Action<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Action<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Action<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Action<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Action<System.ValueTuple<object,object>>
    // System.Action<UnityEngine.EventSystems.RaycastResult>
    // System.Action<byte>
    // System.Action<float,object>
    // System.Action<float>
    // System.Action<int,byte>
    // System.Action<int,int,int>
    // System.Action<int,int>
    // System.Action<int,object,object>
    // System.Action<int>
    // System.Action<long>
    // System.Action<object,object,RTSLockstep.Vector2d>
    // System.Action<object,object,object>
    // System.Action<object,object>
    // System.Action<object>
    // System.Collections.Generic.ArraySortHelper<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.ArraySortHelper<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.ArraySortHelper<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.ArraySortHelper<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.ArraySortHelper<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.ArraySortHelper<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.ArraySortHelper<System.ValueTuple<object,object>>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.ArraySortHelper<float>
    // System.Collections.Generic.ArraySortHelper<int>
    // System.Collections.Generic.ArraySortHelper<long>
    // System.Collections.Generic.ArraySortHelper<object>
    // System.Collections.Generic.Comparer<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.Comparer<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.Comparer<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.Comparer<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.Comparer<RTSLockstep.Vector2d>
    // System.Collections.Generic.Comparer<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.Comparer<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.Comparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.Comparer<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.Comparer<float>
    // System.Collections.Generic.Comparer<int>
    // System.Collections.Generic.Comparer<long>
    // System.Collections.Generic.Comparer<object>
    // System.Collections.Generic.Dictionary.Enumerator<System.ValueTuple<int,int>,object>
    // System.Collections.Generic.Dictionary.Enumerator<System.ValueTuple<object,object>,int>
    // System.Collections.Generic.Dictionary.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>
    // System.Collections.Generic.Dictionary.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>
    // System.Collections.Generic.Dictionary.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>
    // System.Collections.Generic.Dictionary.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>
    // System.Collections.Generic.Dictionary.Enumerator<int,System.ValueTuple<object,int>>
    // System.Collections.Generic.Dictionary.Enumerator<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.Enumerator<int,float>
    // System.Collections.Generic.Dictionary.Enumerator<int,int>
    // System.Collections.Generic.Dictionary.Enumerator<int,object>
    // System.Collections.Generic.Dictionary.Enumerator<long,object>
    // System.Collections.Generic.Dictionary.Enumerator<object,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<System.ValueTuple<int,int>,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<System.ValueTuple<object,object>,int>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,System.ValueTuple<object,int>>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,float>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,int>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<long,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,object>
    // System.Collections.Generic.Dictionary.KeyCollection<System.ValueTuple<int,int>,object>
    // System.Collections.Generic.Dictionary.KeyCollection<System.ValueTuple<object,object>,int>
    // System.Collections.Generic.Dictionary.KeyCollection<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>
    // System.Collections.Generic.Dictionary.KeyCollection<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>
    // System.Collections.Generic.Dictionary.KeyCollection<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>
    // System.Collections.Generic.Dictionary.KeyCollection<int,MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>
    // System.Collections.Generic.Dictionary.KeyCollection<int,System.ValueTuple<object,int>>
    // System.Collections.Generic.Dictionary.KeyCollection<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.KeyCollection<int,float>
    // System.Collections.Generic.Dictionary.KeyCollection<int,int>
    // System.Collections.Generic.Dictionary.KeyCollection<int,object>
    // System.Collections.Generic.Dictionary.KeyCollection<long,object>
    // System.Collections.Generic.Dictionary.KeyCollection<object,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<System.ValueTuple<int,int>,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<System.ValueTuple<object,object>,int>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,System.ValueTuple<object,int>>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,float>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,int>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<long,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,object>
    // System.Collections.Generic.Dictionary.ValueCollection<System.ValueTuple<int,int>,object>
    // System.Collections.Generic.Dictionary.ValueCollection<System.ValueTuple<object,object>,int>
    // System.Collections.Generic.Dictionary.ValueCollection<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>
    // System.Collections.Generic.Dictionary.ValueCollection<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>
    // System.Collections.Generic.Dictionary.ValueCollection<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>
    // System.Collections.Generic.Dictionary.ValueCollection<int,MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>
    // System.Collections.Generic.Dictionary.ValueCollection<int,System.ValueTuple<object,int>>
    // System.Collections.Generic.Dictionary.ValueCollection<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary.ValueCollection<int,float>
    // System.Collections.Generic.Dictionary.ValueCollection<int,int>
    // System.Collections.Generic.Dictionary.ValueCollection<int,object>
    // System.Collections.Generic.Dictionary.ValueCollection<long,object>
    // System.Collections.Generic.Dictionary.ValueCollection<object,object>
    // System.Collections.Generic.Dictionary<System.ValueTuple<int,int>,object>
    // System.Collections.Generic.Dictionary<System.ValueTuple<object,object>,int>
    // System.Collections.Generic.Dictionary<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>
    // System.Collections.Generic.Dictionary<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>
    // System.Collections.Generic.Dictionary<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>
    // System.Collections.Generic.Dictionary<int,MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>
    // System.Collections.Generic.Dictionary<int,System.ValueTuple<object,int>>
    // System.Collections.Generic.Dictionary<int,UnityEngine.Vector3>
    // System.Collections.Generic.Dictionary<int,float>
    // System.Collections.Generic.Dictionary<int,int>
    // System.Collections.Generic.Dictionary<int,object>
    // System.Collections.Generic.Dictionary<long,object>
    // System.Collections.Generic.Dictionary<object,object>
    // System.Collections.Generic.EqualityComparer<MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>
    // System.Collections.Generic.EqualityComparer<MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>
    // System.Collections.Generic.EqualityComparer<MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>
    // System.Collections.Generic.EqualityComparer<MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>
    // System.Collections.Generic.EqualityComparer<RTSLockstep.Vector2d>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<int,int>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<object,int>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.EqualityComparer<UnityEngine.Vector3>
    // System.Collections.Generic.EqualityComparer<byte>
    // System.Collections.Generic.EqualityComparer<float>
    // System.Collections.Generic.EqualityComparer<int>
    // System.Collections.Generic.EqualityComparer<long>
    // System.Collections.Generic.EqualityComparer<object>
    // System.Collections.Generic.HashSet.Enumerator<int>
    // System.Collections.Generic.HashSet.Enumerator<object>
    // System.Collections.Generic.HashSet<int>
    // System.Collections.Generic.HashSet<object>
    // System.Collections.Generic.HashSetEqualityComparer<int>
    // System.Collections.Generic.HashSetEqualityComparer<object>
    // System.Collections.Generic.ICollection<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.ICollection<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.ICollection<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.ICollection<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int>,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.ValueTuple<object,object>,int>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<object,int>>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,UnityEngine.Vector3>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,float>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<long,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.ICollection<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.ICollection<System.ValueTuple<object,object>>
    // System.Collections.Generic.ICollection<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.ICollection<float>
    // System.Collections.Generic.ICollection<int>
    // System.Collections.Generic.ICollection<long>
    // System.Collections.Generic.ICollection<object>
    // System.Collections.Generic.IComparer<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.IComparer<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.IComparer<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.IComparer<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.IComparer<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.IComparer<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.IComparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.IComparer<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.IComparer<float>
    // System.Collections.Generic.IComparer<int>
    // System.Collections.Generic.IComparer<long>
    // System.Collections.Generic.IComparer<object>
    // System.Collections.Generic.IDictionary<int,int>
    // System.Collections.Generic.IEnumerable<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.IEnumerable<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.IEnumerable<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.IEnumerable<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int>,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.ValueTuple<object,object>,int>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<object,int>>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,UnityEngine.Vector3>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,float>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<long,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.IEnumerable<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.IEnumerable<System.ValueTuple<object,object>>
    // System.Collections.Generic.IEnumerable<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.IEnumerable<float>
    // System.Collections.Generic.IEnumerable<int>
    // System.Collections.Generic.IEnumerable<long>
    // System.Collections.Generic.IEnumerable<object>
    // System.Collections.Generic.IEnumerator<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.IEnumerator<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.IEnumerator<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.IEnumerator<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int>,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.ValueTuple<object,object>,int>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<object,int>>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,UnityEngine.Vector3>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,float>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<long,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.IEnumerator<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.IEnumerator<System.ValueTuple<object,object>>
    // System.Collections.Generic.IEnumerator<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.IEnumerator<float>
    // System.Collections.Generic.IEnumerator<int>
    // System.Collections.Generic.IEnumerator<long>
    // System.Collections.Generic.IEnumerator<object>
    // System.Collections.Generic.IEqualityComparer<System.ValueTuple<int,int>>
    // System.Collections.Generic.IEqualityComparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.IEqualityComparer<int>
    // System.Collections.Generic.IEqualityComparer<long>
    // System.Collections.Generic.IEqualityComparer<object>
    // System.Collections.Generic.IList<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.IList<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.IList<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.IList<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.IList<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.IList<System.ValueTuple<object,object>>
    // System.Collections.Generic.IList<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.IList<float>
    // System.Collections.Generic.IList<int>
    // System.Collections.Generic.IList<long>
    // System.Collections.Generic.IList<object>
    // System.Collections.Generic.IReadOnlyCollection<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.IReadOnlyCollection<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.IReadOnlyCollection<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.IReadOnlyCollection<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.IReadOnlyCollection<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.IReadOnlyCollection<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.IReadOnlyCollection<int>
    // System.Collections.Generic.IReadOnlyCollection<object>
    // System.Collections.Generic.IReadOnlyDictionary<int,System.ValueTuple<object,int>>
    // System.Collections.Generic.IReadOnlyDictionary<int,int>
    // System.Collections.Generic.IReadOnlyList<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.IReadOnlyList<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.IReadOnlyList<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.IReadOnlyList<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.IReadOnlyList<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.IReadOnlyList<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.IReadOnlyList<int>
    // System.Collections.Generic.IReadOnlyList<object>
    // System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int>,object>
    // System.Collections.Generic.KeyValuePair<System.ValueTuple<object,object>,int>
    // System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>
    // System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>
    // System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>
    // System.Collections.Generic.KeyValuePair<int,MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>
    // System.Collections.Generic.KeyValuePair<int,System.ValueTuple<object,int>>
    // System.Collections.Generic.KeyValuePair<int,UnityEngine.Vector3>
    // System.Collections.Generic.KeyValuePair<int,float>
    // System.Collections.Generic.KeyValuePair<int,int>
    // System.Collections.Generic.KeyValuePair<int,object>
    // System.Collections.Generic.KeyValuePair<long,object>
    // System.Collections.Generic.KeyValuePair<object,object>
    // System.Collections.Generic.List.Enumerator<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.List.Enumerator<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.List.Enumerator<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.List.Enumerator<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.List.Enumerator<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.List.Enumerator<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.List.Enumerator<System.ValueTuple<object,object>>
    // System.Collections.Generic.List.Enumerator<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.List.Enumerator<float>
    // System.Collections.Generic.List.Enumerator<int>
    // System.Collections.Generic.List.Enumerator<long>
    // System.Collections.Generic.List.Enumerator<object>
    // System.Collections.Generic.List<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.List<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.List<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.List<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.List<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.List<System.ValueTuple<object,object>>
    // System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.List<float>
    // System.Collections.Generic.List<int>
    // System.Collections.Generic.List<long>
    // System.Collections.Generic.List<object>
    // System.Collections.Generic.ObjectComparer<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.Generic.ObjectComparer<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.Generic.ObjectComparer<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.Generic.ObjectComparer<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.Generic.ObjectComparer<RTSLockstep.Vector2d>
    // System.Collections.Generic.ObjectComparer<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.ObjectComparer<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.Generic.ObjectComparer<float>
    // System.Collections.Generic.ObjectComparer<int>
    // System.Collections.Generic.ObjectComparer<long>
    // System.Collections.Generic.ObjectComparer<object>
    // System.Collections.Generic.ObjectEqualityComparer<MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FinishFlight>
    // System.Collections.Generic.ObjectEqualityComparer<MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.FlightHeight>
    // System.Collections.Generic.ObjectEqualityComparer<MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.MuzzleAlign>
    // System.Collections.Generic.ObjectEqualityComparer<MvxGame.HotAssemblies.Presentation.Views.ParabolaArc>
    // System.Collections.Generic.ObjectEqualityComparer<RTSLockstep.Vector2d>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<int,int>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<object,int>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.ObjectEqualityComparer<UnityEngine.Vector3>
    // System.Collections.Generic.ObjectEqualityComparer<byte>
    // System.Collections.Generic.ObjectEqualityComparer<float>
    // System.Collections.Generic.ObjectEqualityComparer<int>
    // System.Collections.Generic.ObjectEqualityComparer<long>
    // System.Collections.Generic.ObjectEqualityComparer<object>
    // System.Collections.Generic.Queue.Enumerator<object>
    // System.Collections.Generic.Queue<object>
    // System.Collections.ObjectModel.ReadOnlyCollection<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Collections.ObjectModel.ReadOnlyCollection<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Collections.ObjectModel.ReadOnlyCollection<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Collections.ObjectModel.ReadOnlyCollection<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Collections.ObjectModel.ReadOnlyCollection<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<object,object>>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.EventSystems.RaycastResult>
    // System.Collections.ObjectModel.ReadOnlyCollection<float>
    // System.Collections.ObjectModel.ReadOnlyCollection<int>
    // System.Collections.ObjectModel.ReadOnlyCollection<long>
    // System.Collections.ObjectModel.ReadOnlyCollection<object>
    // System.Comparison<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Comparison<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Comparison<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Comparison<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Comparison<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Comparison<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Comparison<System.ValueTuple<object,object>>
    // System.Comparison<UnityEngine.EventSystems.RaycastResult>
    // System.Comparison<float>
    // System.Comparison<int>
    // System.Comparison<long>
    // System.Comparison<object>
    // System.Dynamic.Utils.CacheDict.Entry<object,object>
    // System.Dynamic.Utils.CacheDict<object,object>
    // System.EventHandler<int>
    // System.EventHandler<object>
    // System.Func<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // System.Func<MvxGame.Domain.Battle.Formation.RoundRespawn,object>
    // System.Func<MvxGame.Domain.Battle.Formation.UnitsPlaced,object>
    // System.Func<System.Threading.Tasks.VoidTaskResult>
    // System.Func<System.ValueTuple<object,object>,byte>
    // System.Func<System.ValueTuple<object,object>,object>
    // System.Func<byte>
    // System.Func<int,int,byte>
    // System.Func<int,object>
    // System.Func<object,MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // System.Func<object,System.Threading.Tasks.VoidTaskResult>
    // System.Func<object,UnityEngine.Vector3>
    // System.Func<object,byte>
    // System.Func<object,object,RTSLockstep.Vector2d,object>
    // System.Func<object,object,byte,object,object>
    // System.Func<object,object,object>
    // System.Func<object,object>
    // System.Func<object>
    // System.IComparable<RTSLockstep.FixedPointNumber>
    // System.IEquatable<RTSLockstep.FixedPointNumber>
    // System.IEquatable<object>
    // System.Linq.Buffer<object>
    // System.Linq.Enumerable.Iterator<System.ValueTuple<object,object>>
    // System.Linq.Enumerable.Iterator<object>
    // System.Linq.Enumerable.WhereEnumerableIterator<object>
    // System.Linq.Enumerable.WhereSelectArrayIterator<System.ValueTuple<object,object>,object>
    // System.Linq.Enumerable.WhereSelectEnumerableIterator<System.ValueTuple<object,object>,object>
    // System.Linq.Enumerable.WhereSelectListIterator<System.ValueTuple<object,object>,object>
    // System.Nullable<MvxGame.Domain.Battle.Formation.FormationDepenetration.Walls>
    // System.Nullable<RTSLockstep.Vector2d>
    // System.Nullable<UnityEngine.Vector3>
    // System.Nullable<byte>
    // System.Nullable<int>
    // System.Predicate<MvxGame.Domain.Battle.Combat.ModifierEffect>
    // System.Predicate<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>
    // System.Predicate<MvxGame.Domain.Battle.Formation.SpawnedUnitDataD>
    // System.Predicate<MvxGame.Domain.Battle.Formation.UnitPlacement>
    // System.Predicate<System.Collections.Generic.KeyValuePair<int,int>>
    // System.Predicate<System.ValueTuple<object,RTSLockstep.Vector2d>>
    // System.Predicate<System.ValueTuple<object,object>>
    // System.Predicate<UnityEngine.EventSystems.RaycastResult>
    // System.Predicate<float>
    // System.Predicate<int>
    // System.Predicate<long>
    // System.Predicate<object>
    // System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>
    // System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.Threading.Tasks.VoidTaskResult>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<byte>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.Threading.Tasks.VoidTaskResult>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<byte>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<object>
    // System.Runtime.CompilerServices.ReadOnlyCollectionBuilder.Enumerator<object>
    // System.Runtime.CompilerServices.ReadOnlyCollectionBuilder<object>
    // System.Runtime.CompilerServices.TaskAwaiter<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // System.Runtime.CompilerServices.TaskAwaiter<System.Threading.Tasks.VoidTaskResult>
    // System.Runtime.CompilerServices.TaskAwaiter<byte>
    // System.Runtime.CompilerServices.TaskAwaiter<object>
    // System.Runtime.CompilerServices.TrueReadOnlyCollection<object>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.Threading.Tasks.VoidTaskResult>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<byte>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<object>
    // System.Threading.Tasks.Task<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // System.Threading.Tasks.Task<System.Threading.Tasks.VoidTaskResult>
    // System.Threading.Tasks.Task<byte>
    // System.Threading.Tasks.Task<object>
    // System.Threading.Tasks.TaskCompletionSource<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // System.Threading.Tasks.TaskCompletionSource<byte>
    // System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<System.Threading.Tasks.VoidTaskResult>
    // System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<byte>
    // System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<object>
    // System.Threading.Tasks.TaskFactory<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>
    // System.Threading.Tasks.TaskFactory<System.Threading.Tasks.VoidTaskResult>
    // System.Threading.Tasks.TaskFactory<byte>
    // System.Threading.Tasks.TaskFactory<object>
    // System.ValueTuple<int,int>
    // System.ValueTuple<object,RTSLockstep.Vector2d>
    // System.ValueTuple<object,int>
    // System.ValueTuple<object,object>
    // }}

    public void RefMethods()
    {
        // object DG.Tweening.TweenSettingsExtensions.OnComplete<object>(object,DG.Tweening.TweenCallback)
        // object DG.Tweening.TweenSettingsExtensions.SetEase<object>(object,DG.Tweening.Ease)
        // object DG.Tweening.TweenSettingsExtensions.SetEase<object>(object,DG.Tweening.Ease,float,float)
        // object DG.Tweening.TweenSettingsExtensions.SetLoops<object>(object,int,DG.Tweening.LoopType)
        // object DG.Tweening.TweenSettingsExtensions.SetTarget<object>(object,object)
        // object DG.Tweening.TweenSettingsExtensions.SetUpdate<object>(object,bool)
        // string Luban.StringUtil.CollectionToString<float>(System.Collections.Generic.IEnumerable<float>)
        // string Luban.StringUtil.CollectionToString<int>(System.Collections.Generic.IEnumerable<int>)
        // string Luban.StringUtil.CollectionToString<object>(System.Collections.Generic.IEnumerable<object>)
        // object Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<object>(System.IServiceProvider)
        // object Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetService<object>(System.IServiceProvider)
        // Microsoft.Extensions.Logging.ILogger<object> Microsoft.Extensions.Logging.LoggerFactoryExtensions.CreateLogger<object>(Microsoft.Extensions.Logging.ILoggerFactory)
        // MvvmCross.Binding.BindingContext.MvxFluentBindingDescription<object,object> MvvmCross.Binding.BindingContext.MvxFluentBindingDescriptionSet<object,object>.Bind<object>(object)
        // Microsoft.Extensions.Logging.ILogger<object> MvvmCross.Logging.MvxLogHost.GetLog<object>()
        // System.Threading.Tasks.Task<bool> MvvmCross.Navigation.IMvxNavigationService.Navigate<object,object>(object,MvvmCross.ViewModels.IMvxBundle,System.Threading.CancellationToken)
        // System.Threading.Tasks.Task<bool> MvvmCross.Navigation.IMvxNavigationService.Navigate<object>(MvvmCross.ViewModels.IMvxBundle,System.Threading.CancellationToken)
        // System.Threading.Tasks.Task<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult> MvvmCross.Plugin.Interactions.IMvxInteractionFacade.ShowDialogAsync<object,MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>(System.Action<object>,System.Func<object,System.Threading.Tasks.Task>)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.RaisePropertyChanging<byte>(MvvmCross.ViewModels.MvxPropertyChangingEventArgs<byte>)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.RaisePropertyChanging<byte>(byte,string)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.RaisePropertyChanging<float>(MvvmCross.ViewModels.MvxPropertyChangingEventArgs<float>)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.RaisePropertyChanging<float>(float,string)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.RaisePropertyChanging<int>(MvvmCross.ViewModels.MvxPropertyChangingEventArgs<int>)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.RaisePropertyChanging<int>(int,string)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.RaisePropertyChanging<object>(MvvmCross.ViewModels.MvxPropertyChangingEventArgs<object>)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.RaisePropertyChanging<object>(object,string)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.SetProperty<byte>(byte&,byte,string)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.SetProperty<float>(float&,float,string)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.SetProperty<int>(int&,int,string)
        // bool MvvmCross.ViewModels.MvxNotifyPropertyChanged.SetProperty<object>(object&,object,string)
        // System.Void MvxCross.Bindings.MvxNestedViewBinding<object,object>.To<object>(System.Func<object,object>)
        // System.Void MvxCross.Bindings.MvxViewBindingSet<object>.BindNestedViewList<object,object>(System.Collections.Generic.IReadOnlyList<object>,string,string)
        // System.Threading.Tasks.Task<object> MvxCross.ViewModels.MvxViewModelExtensions.CreateNestedViewModel<object,int>(MvvmCross.ViewModels.MvxViewModel,int)
        // System.Threading.Tasks.Task<object> MvxCross.ViewModels.MvxViewModelExtensions.CreateNestedViewModel<object,object>(MvvmCross.ViewModels.MvxViewModel,object)
        // System.Threading.Tasks.Task<object> MvxCross.ViewModels.MvxViewModelExtensions.CreateNestedViewModel<object>(MvvmCross.ViewModels.MvxViewModel)
        // System.Threading.Tasks.Task<object> MvxFramework.Runtime.EngineAssets.IMvxUnityResourceLoader.LoadAsync<object>(string,System.Threading.CancellationToken)
        // object Newtonsoft.Json.JsonConvert.DeserializeObject<object>(string)
        // object Newtonsoft.Json.JsonConvert.DeserializeObject<object>(string,Newtonsoft.Json.JsonSerializerSettings)
        // object System.Activator.CreateInstance<object>()
        // MvxGame.Domain.Battle.Draft.DraftPoolCardWeight[] System.Array.Empty<MvxGame.Domain.Battle.Draft.DraftPoolCardWeight>()
        // int[] System.Array.Empty<int>()
        // object[] System.Array.Empty<object>()
        // int System.Array.IndexOf<int>(int[],int)
        // int System.Array.IndexOf<object>(object[],object)
        // int System.Array.IndexOfImpl<int>(int[],int,int,int)
        // int System.Array.IndexOfImpl<object>(object[],object,int,int)
        // System.Void System.Array.Resize<object>(object[]&,int)
        // System.Collections.ObjectModel.ReadOnlyCollection<object> System.Dynamic.Utils.CollectionExtensions.ToReadOnly<object>(System.Collections.Generic.IEnumerable<object>)
        // bool System.Enum.TryParse<int>(string,bool,int&)
        // System.Collections.Generic.IEnumerable<object> System.Linq.Enumerable.Empty<object>()
        // System.Collections.Generic.IEnumerable<object> System.Linq.Enumerable.Select<System.ValueTuple<object,object>,object>(System.Collections.Generic.IEnumerable<System.ValueTuple<object,object>>,System.Func<System.ValueTuple<object,object>,object>)
        // object[] System.Linq.Enumerable.ToArray<object>(System.Collections.Generic.IEnumerable<object>)
        // System.Collections.Generic.IEnumerable<object> System.Linq.Enumerable.Iterator<System.ValueTuple<object,object>>.Select<object>(System.Func<System.ValueTuple<object,object>,object>)
        // System.Linq.Expressions.Expression<object> System.Linq.Expressions.Expression.Lambda<object>(System.Linq.Expressions.Expression,System.Linq.Expressions.ParameterExpression[])
        // System.Linq.Expressions.Expression<object> System.Linq.Expressions.Expression.Lambda<object>(System.Linq.Expressions.Expression,bool,System.Collections.Generic.IEnumerable<System.Linq.Expressions.ParameterExpression>)
        // System.Linq.Expressions.Expression<object> System.Linq.Expressions.Expression.Lambda<object>(System.Linq.Expressions.Expression,string,bool,System.Collections.Generic.IEnumerable<System.Linq.Expressions.ParameterExpression>)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<MvxFramework.Runtime.Asynchronous.MvxAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleToastViewModel.<RunAsync>d__19>(MvxFramework.Runtime.Asynchronous.MvxAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleToastViewModel.<RunAsync>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<MvxFramework.Runtime.Asynchronous.MvxAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<AdvanceAfterBattleAsync>d__66>(MvxFramework.Runtime.Asynchronous.MvxAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<AdvanceAfterBattleAsync>d__66&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<MvxFramework.Runtime.Asynchronous.MvxAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<ShowWaitingForOpponentAsync>d__83>(MvxFramework.Runtime.Asynchronous.MvxAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<ShowWaitingForOpponentAsync>d__83&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Draft.DraftSpawnCardEffect.<PlayCoreAsync>d__6>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Draft.DraftSpawnCardEffect.<PlayCoreAsync>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Draft.DraftState.<ApplyPickAsync>d__67>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Draft.DraftState.<ApplyPickAsync>d__67&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Draft.DraftState.<DraftRoundEndedAsync>d__73>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Draft.DraftState.<DraftRoundEndedAsync>d__73&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Draft.DraftState.<SelectAsync>d__66>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Draft.DraftState.<SelectAsync>d__66&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Draft.DraftState.<StartOpponentDraftAsync>d__70>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Draft.DraftState.<StartOpponentDraftAsync>d__70&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.AwaitableEvent.<Run>d__6<object>>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.AwaitableEvent.<Run>d__6<object>&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.BattleRoundSession.<NotifyRoundFlowWhenSettledAsync>d__49>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.BattleRoundSession.<NotifyRoundFlowWhenSettledAsync>d__49&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.Board.<ArrangeUnits>d__62>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.Board.<ArrangeUnits>d__62&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.Board.<RespawnBetweenRounds>d__60>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.Board.<RespawnBetweenRounds>d__60&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.Board.<RespawnUnits>d__61>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.Board.<RespawnUnits>d__61&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.Board.<SettleRound>d__38>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.Board.<SettleRound>d__38&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.Board.<SpawnUnits>d__45>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.Board.<SpawnUnits>d__45&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Application.BattleService.<RespawnDraftedUnitsAsync>d__101>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Application.BattleService.<RespawnDraftedUnitsAsync>d__101&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadLocalizationSafeAsync>d__19>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadLocalizationSafeAsync>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadTableWithLanguage>d__25>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadTableWithLanguage>d__25&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Infrastructure.UnitVisualService.<PreloadAsync>d__8>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Infrastructure.UnitVisualService.<PreloadAsync>d__8&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Infrastructure.VfxService.<PreloadAsync>d__6>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Infrastructure.VfxService.<PreloadAsync>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleInteractionExtensions.<ObserveAsync>d__1>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleInteractionExtensions.<ObserveAsync>d__1&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleToastViewModel.<RunAsync>d__19>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleToastViewModel.<RunAsync>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<AdvanceAfterBattleAsync>d__66>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<AdvanceAfterBattleAsync>d__66&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<OnExitCommand>d__68>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<OnExitCommand>d__68&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<Initialize>d__65>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<Initialize>d__65&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunOnDraftEndedAsync>d__86>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunOnDraftEndedAsync>d__86&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunSafeAsync>d__70>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunSafeAsync>d__70&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.CardSlotViewModel.<Initialize>d__26>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.CardSlotViewModel.<Initialize>d__26&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LevelEntryViewModel.<OnClickCommand>d__13>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LevelEntryViewModel.<OnClickCommand>d__13&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<Initialize>d__2>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<Initialize>d__2&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<SelectAsync>d__3>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<SelectAsync>d__3&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<Initialize>d__9>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<Initialize>d__9&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildCardsAsync>d__38>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildCardsAsync>d__38&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<Initialize>d__37>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<Initialize>d__37&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<Initialize>d__33>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<Initialize>d__33&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<OnBattleCommand>d__34>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<OnBattleCommand>d__34&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<Initialize>d__11>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<Initialize>d__11&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<SelectAsync>d__12>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<SelectAsync>d__12&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyViewModel.<Initialize>d__19>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyViewModel.<Initialize>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<PlayAsync>d__22>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<PlayAsync>d__22&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.TaskCancellationExtensions.<WithCancellationAsync>d__0>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.TaskCancellationExtensions.<WithCancellationAsync>d__0&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnEquipAsync>d__42>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnEquipAsync>d__42&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnInfoAsync>d__41>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnInfoAsync>d__41&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.BattleView.<NotifySpawnEndAsync>d__69>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.BattleView.<NotifySpawnEndAsync>d__69&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.BattleView.<PreloadBattleAudioAsync>d__91>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.BattleView.<PreloadBattleAudioAsync>d__91&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.BattleView.<ResumeNextRoundAsync>d__52>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.BattleView.<ResumeNextRoundAsync>d__52&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.ContentViews.LobbyMainView.<OnViewDidAppear>d__2>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.ContentViews.LobbyMainView.<OnViewDidAppear>d__2&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.LobbyView.<OnViewDidAppear>d__7>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.LobbyView.<OnViewDidAppear>d__7&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.ModalMaskView.<OnViewWillAppear>d__6>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.ModalMaskView.<OnViewWillAppear>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunOnDraftEndedAsync>d__86>(System.Runtime.CompilerServices.TaskAwaiter<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunOnDraftEndedAsync>d__86&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.Domain.Battle.Draft.DraftState.<PlayAndWaitPlayedAsync>d__69>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.Domain.Battle.Draft.DraftState.<PlayAndWaitPlayedAsync>d__69&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<OnExitCommand>d__68>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<OnExitCommand>d__68&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<CloseAsync>d__87>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<CloseAsync>d__87&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.LevelEntryViewModel.<OnClickCommand>d__13>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.LevelEntryViewModel.<OnClickCommand>d__13&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyEntranceItemViewModel.<OpenAsync>d__18>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyEntranceItemViewModel.<OpenAsync>d__18&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<OnBattleCommand>d__34>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<OnBattleCommand>d__34&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<CloseSafeAsync>d__23>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<CloseSafeAsync>d__23&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<PlayAsync>d__22>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<PlayAsync>d__22&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.Domain.Battle.Draft.DraftState.<PlayAndWaitPlayedAsync>d__69>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.Domain.Battle.Draft.DraftState.<PlayAndWaitPlayedAsync>d__69&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.Domain.Battle.Draft.DraftState.<StartOpponentDraftAsync>d__70>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.Domain.Battle.Draft.DraftState.<StartOpponentDraftAsync>d__70&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Application.BattleService.<PlayDraftCardAsync>d__79>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Application.BattleService.<PlayDraftCardAsync>d__79&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadBaseTablesAsync>d__26>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadBaseTablesAsync>d__26&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadLocalizationAsync>d__27>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadLocalizationAsync>d__27&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.CardSlotViewModel.<Initialize>d__26>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.CardSlotViewModel.<Initialize>d__26&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<Initialize>d__9>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<Initialize>d__9&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildCardsAsync>d__38>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildCardsAsync>d__38&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildDeployedSlotsAsync>d__39>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildDeployedSlotsAsync>d__39&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<Initialize>d__37>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<Initialize>d__37&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<Initialize>d__33>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<Initialize>d__33&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyViewModel.<Initialize>d__19>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyViewModel.<Initialize>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.TaskCancellationExtensions.<WithCancellationAsync>d__0>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.TaskCancellationExtensions.<WithCancellationAsync>d__0&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.Views.BattleView.<ReplacePlaceholderAsync>d__100>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.Views.BattleView.<ReplacePlaceholderAsync>d__100&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.<LoadBulletPrefabAsync>d__31>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.<LoadBulletPrefabAsync>d__31&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.YieldAwaitable.YieldAwaiter,MvxGame.HotAssemblies.Application.BattleService.<RespawnDraftedUnitsAsync>d__101>(System.Runtime.CompilerServices.YieldAwaitable.YieldAwaiter&,MvxGame.HotAssemblies.Application.BattleService.<RespawnDraftedUnitsAsync>d__101&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.YieldAwaitable.YieldAwaiter,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6>(System.Runtime.CompilerServices.YieldAwaitable.YieldAwaiter&,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<MvxFramework.Runtime.Asynchronous.MvxAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleToastViewModel.<RunAsync>d__19>(MvxFramework.Runtime.Asynchronous.MvxAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleToastViewModel.<RunAsync>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<MvxFramework.Runtime.Asynchronous.MvxAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<AdvanceAfterBattleAsync>d__66>(MvxFramework.Runtime.Asynchronous.MvxAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<AdvanceAfterBattleAsync>d__66&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<MvxFramework.Runtime.Asynchronous.MvxAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<ShowWaitingForOpponentAsync>d__83>(MvxFramework.Runtime.Asynchronous.MvxAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<ShowWaitingForOpponentAsync>d__83&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Draft.DraftSpawnCardEffect.<PlayCoreAsync>d__6>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Draft.DraftSpawnCardEffect.<PlayCoreAsync>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Draft.DraftState.<ApplyPickAsync>d__67>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Draft.DraftState.<ApplyPickAsync>d__67&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Draft.DraftState.<DraftRoundEndedAsync>d__73>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Draft.DraftState.<DraftRoundEndedAsync>d__73&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Draft.DraftState.<SelectAsync>d__66>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Draft.DraftState.<SelectAsync>d__66&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Draft.DraftState.<StartOpponentDraftAsync>d__70>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Draft.DraftState.<StartOpponentDraftAsync>d__70&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.AwaitableEvent.<Run>d__6<object>>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.AwaitableEvent.<Run>d__6<object>&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.BattleRoundSession.<NotifyRoundFlowWhenSettledAsync>d__49>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.BattleRoundSession.<NotifyRoundFlowWhenSettledAsync>d__49&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.Board.<ArrangeUnits>d__62>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.Board.<ArrangeUnits>d__62&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.Board.<RespawnBetweenRounds>d__60>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.Board.<RespawnBetweenRounds>d__60&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.Board.<RespawnUnits>d__61>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.Board.<RespawnUnits>d__61&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.Board.<SettleRound>d__38>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.Board.<SettleRound>d__38&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.Domain.Battle.Formation.Board.<SpawnUnits>d__45>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.Domain.Battle.Formation.Board.<SpawnUnits>d__45&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Application.BattleService.<RespawnDraftedUnitsAsync>d__101>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Application.BattleService.<RespawnDraftedUnitsAsync>d__101&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadLocalizationSafeAsync>d__19>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadLocalizationSafeAsync>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadTableWithLanguage>d__25>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadTableWithLanguage>d__25&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Infrastructure.UnitVisualService.<PreloadAsync>d__8>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Infrastructure.UnitVisualService.<PreloadAsync>d__8&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Infrastructure.VfxService.<PreloadAsync>d__6>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Infrastructure.VfxService.<PreloadAsync>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleInteractionExtensions.<ObserveAsync>d__1>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleInteractionExtensions.<ObserveAsync>d__1&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleToastViewModel.<RunAsync>d__19>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleToastViewModel.<RunAsync>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<AdvanceAfterBattleAsync>d__66>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<AdvanceAfterBattleAsync>d__66&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<OnExitCommand>d__68>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<OnExitCommand>d__68&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<Initialize>d__65>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<Initialize>d__65&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunOnDraftEndedAsync>d__86>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunOnDraftEndedAsync>d__86&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunSafeAsync>d__70>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunSafeAsync>d__70&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.CardSlotViewModel.<Initialize>d__26>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.CardSlotViewModel.<Initialize>d__26&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LevelEntryViewModel.<OnClickCommand>d__13>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LevelEntryViewModel.<OnClickCommand>d__13&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<Initialize>d__2>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<Initialize>d__2&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<SelectAsync>d__3>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<SelectAsync>d__3&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<Initialize>d__9>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<Initialize>d__9&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildCardsAsync>d__38>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildCardsAsync>d__38&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<Initialize>d__37>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<Initialize>d__37&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<Initialize>d__33>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<Initialize>d__33&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<OnBattleCommand>d__34>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<OnBattleCommand>d__34&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<Initialize>d__11>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<Initialize>d__11&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<SelectAsync>d__12>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<SelectAsync>d__12&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyViewModel.<Initialize>d__19>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyViewModel.<Initialize>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<PlayAsync>d__22>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<PlayAsync>d__22&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.TaskCancellationExtensions.<WithCancellationAsync>d__0>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.TaskCancellationExtensions.<WithCancellationAsync>d__0&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnEquipAsync>d__42>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnEquipAsync>d__42&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnInfoAsync>d__41>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnInfoAsync>d__41&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.BattleView.<NotifySpawnEndAsync>d__69>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.BattleView.<NotifySpawnEndAsync>d__69&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.BattleView.<PreloadBattleAudioAsync>d__91>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.BattleView.<PreloadBattleAudioAsync>d__91&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.BattleView.<ResumeNextRoundAsync>d__52>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.BattleView.<ResumeNextRoundAsync>d__52&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.ContentViews.LobbyMainView.<OnViewDidAppear>d__2>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.ContentViews.LobbyMainView.<OnViewDidAppear>d__2&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.LobbyView.<OnViewDidAppear>d__7>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.LobbyView.<OnViewDidAppear>d__7&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Presentation.Views.ModalMaskView.<OnViewWillAppear>d__6>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Presentation.Views.ModalMaskView.<OnViewWillAppear>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunOnDraftEndedAsync>d__86>(System.Runtime.CompilerServices.TaskAwaiter<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunOnDraftEndedAsync>d__86&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.Domain.Battle.Draft.DraftState.<PlayAndWaitPlayedAsync>d__69>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.Domain.Battle.Draft.DraftState.<PlayAndWaitPlayedAsync>d__69&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<OnExitCommand>d__68>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<OnExitCommand>d__68&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<CloseAsync>d__87>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<CloseAsync>d__87&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.LevelEntryViewModel.<OnClickCommand>d__13>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.LevelEntryViewModel.<OnClickCommand>d__13&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyEntranceItemViewModel.<OpenAsync>d__18>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyEntranceItemViewModel.<OpenAsync>d__18&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<OnBattleCommand>d__34>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<OnBattleCommand>d__34&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<CloseSafeAsync>d__23>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<CloseSafeAsync>d__23&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<byte>,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<PlayAsync>d__22>(System.Runtime.CompilerServices.TaskAwaiter<byte>&,MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<PlayAsync>d__22&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.Domain.Battle.Draft.DraftState.<PlayAndWaitPlayedAsync>d__69>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.Domain.Battle.Draft.DraftState.<PlayAndWaitPlayedAsync>d__69&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.Domain.Battle.Draft.DraftState.<StartOpponentDraftAsync>d__70>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.Domain.Battle.Draft.DraftState.<StartOpponentDraftAsync>d__70&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Application.BattleService.<PlayDraftCardAsync>d__79>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Application.BattleService.<PlayDraftCardAsync>d__79&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadBaseTablesAsync>d__26>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadBaseTablesAsync>d__26&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadLocalizationAsync>d__27>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadLocalizationAsync>d__27&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.CardSlotViewModel.<Initialize>d__26>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.CardSlotViewModel.<Initialize>d__26&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<Initialize>d__9>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<Initialize>d__9&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildCardsAsync>d__38>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildCardsAsync>d__38&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildDeployedSlotsAsync>d__39>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildDeployedSlotsAsync>d__39&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<Initialize>d__37>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<Initialize>d__37&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<Initialize>d__33>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<Initialize>d__33&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyViewModel.<Initialize>d__19>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyViewModel.<Initialize>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.TaskCancellationExtensions.<WithCancellationAsync>d__0>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.TaskCancellationExtensions.<WithCancellationAsync>d__0&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.Views.BattleView.<ReplacePlaceholderAsync>d__100>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.Views.BattleView.<ReplacePlaceholderAsync>d__100&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.<LoadBulletPrefabAsync>d__31>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.<LoadBulletPrefabAsync>d__31&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.YieldAwaitable.YieldAwaiter,MvxGame.HotAssemblies.Application.BattleService.<RespawnDraftedUnitsAsync>d__101>(System.Runtime.CompilerServices.YieldAwaitable.YieldAwaiter&,MvxGame.HotAssemblies.Application.BattleService.<RespawnDraftedUnitsAsync>d__101&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.YieldAwaitable.YieldAwaiter,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6>(System.Runtime.CompilerServices.YieldAwaitable.YieldAwaiter&,MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<MvxFramework.Runtime.Asynchronous.MvxAwaiter,MvxGame.HotAssemblies.Infrastructure.MockLoginGateway.<LoginAsync>d__0>(MvxFramework.Runtime.Asynchronous.MvxAwaiter&,MvxGame.HotAssemblies.Infrastructure.MockLoginGateway.<LoginAsync>d__0&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadTextAndReleaseAsync>d__29>(System.Runtime.CompilerServices.TaskAwaiter&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadTextAndReleaseAsync>d__29&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Application.AccountService.<LoginAsync>d__4>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Application.AccountService.<LoginAsync>d__4&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadL10NManifestAsync>d__28>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadL10NManifestAsync>d__28&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadTextAndReleaseAsync>d__29>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadTextAndReleaseAsync>d__29&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Infrastructure.UnitVisualService.<LoadCoreAsync>d__9>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Infrastructure.UnitVisualService.<LoadCoreAsync>d__9&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Infrastructure.VfxService.<LoadCoreAsync>d__7>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Infrastructure.VfxService.<LoadCoreAsync>d__7&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<BuildCurrencyViewModels>d__10>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<BuildCurrencyViewModels>d__10&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<BuildEntrancesAsync>d__35>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<BuildEntrancesAsync>d__35&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<BuildLevelsAsync>d__36>(System.Runtime.CompilerServices.TaskAwaiter<object>&,MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<BuildLevelsAsync>d__36&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Draft.DraftSpawnCardEffect.<PlayCoreAsync>d__6>(MvxGame.Domain.Battle.Draft.DraftSpawnCardEffect.<PlayCoreAsync>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Draft.DraftState.<ApplyPickAsync>d__67>(MvxGame.Domain.Battle.Draft.DraftState.<ApplyPickAsync>d__67&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Draft.DraftState.<DraftRoundEndedAsync>d__73>(MvxGame.Domain.Battle.Draft.DraftState.<DraftRoundEndedAsync>d__73&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Draft.DraftState.<PlayAndWaitPlayedAsync>d__69>(MvxGame.Domain.Battle.Draft.DraftState.<PlayAndWaitPlayedAsync>d__69&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Draft.DraftState.<SelectAsync>d__66>(MvxGame.Domain.Battle.Draft.DraftState.<SelectAsync>d__66&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Draft.DraftState.<StartOpponentDraftAsync>d__70>(MvxGame.Domain.Battle.Draft.DraftState.<StartOpponentDraftAsync>d__70&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Formation.AwaitableEvent.<Run>d__6<object>>(MvxGame.Domain.Battle.Formation.AwaitableEvent.<Run>d__6<object>&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Formation.BattleRoundSession.<NotifyRoundFlowWhenSettledAsync>d__49>(MvxGame.Domain.Battle.Formation.BattleRoundSession.<NotifyRoundFlowWhenSettledAsync>d__49&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Formation.Board.<ArrangeUnits>d__62>(MvxGame.Domain.Battle.Formation.Board.<ArrangeUnits>d__62&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Formation.Board.<RespawnBetweenRounds>d__60>(MvxGame.Domain.Battle.Formation.Board.<RespawnBetweenRounds>d__60&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Formation.Board.<RespawnUnits>d__61>(MvxGame.Domain.Battle.Formation.Board.<RespawnUnits>d__61&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Formation.Board.<SettleRound>d__38>(MvxGame.Domain.Battle.Formation.Board.<SettleRound>d__38&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.Domain.Battle.Formation.Board.<SpawnUnits>d__45>(MvxGame.Domain.Battle.Formation.Board.<SpawnUnits>d__45&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Application.BattleService.<PlayDraftCardAsync>d__79>(MvxGame.HotAssemblies.Application.BattleService.<PlayDraftCardAsync>d__79&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Application.BattleService.<RespawnDraftedUnitsAsync>d__101>(MvxGame.HotAssemblies.Application.BattleService.<RespawnDraftedUnitsAsync>d__101&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadBaseTablesAsync>d__26>(MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadBaseTablesAsync>d__26&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadLocalizationAsync>d__27>(MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadLocalizationAsync>d__27&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadLocalizationSafeAsync>d__19>(MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadLocalizationSafeAsync>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadTableWithLanguage>d__25>(MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<ReloadTableWithLanguage>d__25&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Infrastructure.UnitVisualService.<PreloadAsync>d__8>(MvxGame.HotAssemblies.Infrastructure.UnitVisualService.<PreloadAsync>d__8&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Infrastructure.VfxService.<PreloadAsync>d__6>(MvxGame.HotAssemblies.Infrastructure.VfxService.<PreloadAsync>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6>(MvxGame.HotAssemblies.Presentation.GameAppStart.<NavigateToFirstViewModel>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32>(MvxGame.HotAssemblies.Presentation.LoginViewModel.<DoLoginAsync>d__32&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.BattleInteractionExtensions.<ObserveAsync>d__1>(MvxGame.HotAssemblies.Presentation.ViewModels.BattleInteractionExtensions.<ObserveAsync>d__1&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.BattleToastViewModel.<RunAsync>d__19>(MvxGame.HotAssemblies.Presentation.ViewModels.BattleToastViewModel.<RunAsync>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<AdvanceAfterBattleAsync>d__66>(MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<AdvanceAfterBattleAsync>d__66&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<OnExitCommand>d__68>(MvxGame.HotAssemblies.Presentation.ViewModels.BattleViewModel.<OnExitCommand>d__68&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<CloseAsync>d__87>(MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<CloseAsync>d__87&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<Initialize>d__65>(MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<Initialize>d__65&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunOnDraftEndedAsync>d__86>(MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunOnDraftEndedAsync>d__86&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunSafeAsync>d__70>(MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<RunSafeAsync>d__70&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<ShowWaitingForOpponentAsync>d__83>(MvxGame.HotAssemblies.Presentation.ViewModels.CardDraftViewModel.<ShowWaitingForOpponentAsync>d__83&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.CardSlotViewModel.<Initialize>d__26>(MvxGame.HotAssemblies.Presentation.ViewModels.CardSlotViewModel.<Initialize>d__26&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LevelEntryViewModel.<OnClickCommand>d__13>(MvxGame.HotAssemblies.Presentation.ViewModels.LevelEntryViewModel.<OnClickCommand>d__13&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<Initialize>d__2>(MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<Initialize>d__2&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<SelectAsync>d__3>(MvxGame.HotAssemblies.Presentation.ViewModels.LevelSelectionViewModel.<SelectAsync>d__3&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<Initialize>d__9>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<Initialize>d__9&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildCardsAsync>d__38>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildCardsAsync>d__38&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildDeployedSlotsAsync>d__39>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<BuildDeployedSlotsAsync>d__39&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<Initialize>d__37>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyDeployViewModel.<Initialize>d__37&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyEntranceItemViewModel.<OpenAsync>d__18>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyEntranceItemViewModel.<OpenAsync>d__18&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<Initialize>d__33>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<Initialize>d__33&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<OnBattleCommand>d__34>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<OnBattleCommand>d__34&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<Initialize>d__11>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<Initialize>d__11&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<SelectAsync>d__12>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyStoreViewModel.<SelectAsync>d__12&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyViewModel.<Initialize>d__19>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyViewModel.<Initialize>d__19&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<CloseSafeAsync>d__23>(MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<CloseSafeAsync>d__23&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<PlayAsync>d__22>(MvxGame.HotAssemblies.Presentation.ViewModels.QueueViewModel.<PlayAsync>d__22&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.TaskCancellationExtensions.<WithCancellationAsync>d__0>(MvxGame.HotAssemblies.Presentation.ViewModels.TaskCancellationExtensions.<WithCancellationAsync>d__0&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnEquipAsync>d__42>(MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnEquipAsync>d__42&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnInfoAsync>d__41>(MvxGame.HotAssemblies.Presentation.ViewModels.UnitCardViewModel.<OnInfoAsync>d__41&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.Views.BattleView.<NotifySpawnEndAsync>d__69>(MvxGame.HotAssemblies.Presentation.Views.BattleView.<NotifySpawnEndAsync>d__69&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.Views.BattleView.<PreloadBattleAudioAsync>d__91>(MvxGame.HotAssemblies.Presentation.Views.BattleView.<PreloadBattleAudioAsync>d__91&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.Views.BattleView.<ReplacePlaceholderAsync>d__100>(MvxGame.HotAssemblies.Presentation.Views.BattleView.<ReplacePlaceholderAsync>d__100&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.Views.BattleView.<ResumeNextRoundAsync>d__52>(MvxGame.HotAssemblies.Presentation.Views.BattleView.<ResumeNextRoundAsync>d__52&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.<LoadBulletPrefabAsync>d__31>(MvxGame.HotAssemblies.Presentation.Views.BulletPresenter.<LoadBulletPrefabAsync>d__31&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.Views.ContentViews.LobbyMainView.<OnViewDidAppear>d__2>(MvxGame.HotAssemblies.Presentation.Views.ContentViews.LobbyMainView.<OnViewDidAppear>d__2&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.Views.LobbyView.<OnViewDidAppear>d__7>(MvxGame.HotAssemblies.Presentation.Views.LobbyView.<OnViewDidAppear>d__7&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<MvxGame.HotAssemblies.Presentation.Views.ModalMaskView.<OnViewWillAppear>d__6>(MvxGame.HotAssemblies.Presentation.Views.ModalMaskView.<OnViewWillAppear>d__6&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxCross.ViewModels.MvxViewModelExtensions.<CreateNestedViewModel>d__0<object>>(MvxCross.ViewModels.MvxViewModelExtensions.<CreateNestedViewModel>d__0<object>&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxCross.ViewModels.MvxViewModelExtensions.<CreateNestedViewModel>d__1<object,int>>(MvxCross.ViewModels.MvxViewModelExtensions.<CreateNestedViewModel>d__1<object,int>&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxCross.ViewModels.MvxViewModelExtensions.<CreateNestedViewModel>d__1<object,object>>(MvxCross.ViewModels.MvxViewModelExtensions.<CreateNestedViewModel>d__1<object,object>&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxGame.HotAssemblies.Application.AccountService.<LoginAsync>d__4>(MvxGame.HotAssemblies.Application.AccountService.<LoginAsync>d__4&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadL10NManifestAsync>d__28>(MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadL10NManifestAsync>d__28&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadTextAndReleaseAsync>d__29>(MvxGame.HotAssemblies.Infrastructure.ConfigProvider.<LoadTextAndReleaseAsync>d__29&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxGame.HotAssemblies.Infrastructure.MockLoginGateway.<LoginAsync>d__0>(MvxGame.HotAssemblies.Infrastructure.MockLoginGateway.<LoginAsync>d__0&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxGame.HotAssemblies.Infrastructure.UnitVisualService.<LoadCoreAsync>d__9>(MvxGame.HotAssemblies.Infrastructure.UnitVisualService.<LoadCoreAsync>d__9&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxGame.HotAssemblies.Infrastructure.VfxService.<LoadCoreAsync>d__7>(MvxGame.HotAssemblies.Infrastructure.VfxService.<LoadCoreAsync>d__7&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<BuildCurrencyViewModels>d__10>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyChromeViewModel.<BuildCurrencyViewModels>d__10&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<BuildEntrancesAsync>d__35>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<BuildEntrancesAsync>d__35&)
        // System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<object>.Start<MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<BuildLevelsAsync>d__36>(MvxGame.HotAssemblies.Presentation.ViewModels.LobbyMainViewModel.<BuildLevelsAsync>d__36&)
        // object& System.Runtime.CompilerServices.Unsafe.As<object,object>(object&)
        // System.Void* System.Runtime.CompilerServices.Unsafe.AsPointer<object>(object&)
        // System.Threading.Tasks.Task<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult> System.Threading.Tasks.Task.FromResult<MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult>(MvvmCross.Plugin.Interactions.ViewModels.MvxNoResult)
        // System.Threading.Tasks.Task<object> System.Threading.Tasks.Task.FromResult<object>(object)
        // object UnityEngine.Component.GetComponent<object>()
        // object UnityEngine.Component.GetComponentInChildren<object>(bool)
        // object UnityEngine.Component.GetComponentInParent<object>()
        // object[] UnityEngine.Component.GetComponentsInChildren<object>(bool)
        // object UnityEngine.GameObject.AddComponent<object>()
        // object UnityEngine.GameObject.GetComponent<object>()
        // object UnityEngine.GameObject.GetComponentInChildren<object>(bool)
        // object[] UnityEngine.GameObject.GetComponentsInChildren<object>(bool)
        // bool UnityEngine.GameObject.TryGetComponent<object>(object&)
        // object UnityEngine.Object.FindFirstObjectByType<object>()
        // object UnityEngine.Object.FindObjectOfType<object>()
        // object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Transform)
        // object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Transform,bool)
        // string string.Join<float>(string,System.Collections.Generic.IEnumerable<float>)
        // string string.Join<int>(string,System.Collections.Generic.IEnumerable<int>)
        // string string.Join<object>(string,System.Collections.Generic.IEnumerable<object>)
        // string string.JoinCore<float>(System.Char*,int,System.Collections.Generic.IEnumerable<float>)
        // string string.JoinCore<int>(System.Char*,int,System.Collections.Generic.IEnumerable<int>)
        // string string.JoinCore<object>(System.Char*,int,System.Collections.Generic.IEnumerable<object>)
    }
}
